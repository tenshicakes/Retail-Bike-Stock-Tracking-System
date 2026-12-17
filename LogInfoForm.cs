using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ReaLTaiizor.Controls;

// iText 7 namespaces
using iText.IO.Font.Constants;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;

//Color and Path namespace collisions
using Color = System.Drawing.Color;
using IOPath = System.IO.Path;

namespace Capstone_Montalan
{
    public partial class LogInfoForm : Form
    {
        private DataTable _dataToProcess;
        private string _action;
        private string _currentUserRole;
        private Guid _currentBatchID;
        private bool _isPureLaborRepair = false;

        public string CurrentAction => _action;
        public bool IsPureLaborRepair => _isPureLaborRepair;

        private class ReceiptLineItem
        {
            public int ProductId { get; set; }
            public string ProductName { get; set; }
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal LineTotal => Quantity * UnitPrice;
        }

        public LogInfoForm(DataTable data, string action, bool isPureLaborRepair = false)
        {
            InitializeComponent();
            SetupGridStyle();

            _currentBatchID = Guid.NewGuid();
            _action = action;
            _isPureLaborRepair = isPureLaborRepair;
            _currentUserRole = FetchCurrentUserRole();

            InitializeDataTableSchema();
            WireUpDynamicEvents();
            InitializeFormContent();

            this.Load += (s, e) => ConfigureGridColumns();

            AddItems(data);
        }

        private string FetchCurrentUserRole()
        {
            try
            {
                string query = "SELECT Role FROM Users WHERE UserID = @UserID";
                DataTable dt = DB.GetTable(query, new SqlParameter[]
                {
                    new SqlParameter("@UserID", GlobalVariables.storeduserid)
                });

                if (dt.Rows.Count > 0 && dt.Rows[0]["Role"] != DBNull.Value)
                {
                    return dt.Rows[0]["Role"].ToString().Trim();
                }
            }
            catch
            {
                // Fallback handled below
            }

            return string.Empty;
        }

        private void WireUpDynamicEvents()
        {
            deleterow.Click -= deleterow_Click;
            deleterow.Click += deleterow_Click;

            logformgrid.SelectionChanged -= logformgrid_SelectionChanged;
            logformgrid.SelectionChanged += logformgrid_SelectionChanged;

            logformgrid.DataError -= logformgrid_DataError;
            logformgrid.DataError += logformgrid_DataError;

            transactype.SelectedIndexChanged -= transactype_SelectedIndexChanged;
            transactype.SelectedIndexChanged += transactype_SelectedIndexChanged;

            ConfigureDecimalDungeonInput(amountpaid_txtbox, OnPaymentInputChanged);
            ConfigureDecimalDungeonInput(laborfee_txtbox, OnPaymentInputChanged);

            if (description != null)
            {
                description.TextChanged -= OnDescriptionChanged;
                description.TextChanged += OnDescriptionChanged;

                TextBox innerDescTb = description.Controls.OfType<TextBox>().FirstOrDefault();
                if (innerDescTb != null)
                {
                    innerDescTb.TextChanged -= OnDescriptionChanged;
                    innerDescTb.TextChanged += OnDescriptionChanged;
                }
            }
        }

        private string GetDescriptionText()
        {
            if (description == null)
                return string.Empty;

            TextBox innerDescTb = description.Controls.OfType<TextBox>().FirstOrDefault();
            string raw = innerDescTb != null ? innerDescTb.Text : description.Text;
            return (raw ?? string.Empty).Trim();
        }

        private void OnDescriptionChanged(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        private void ConfigureDecimalDungeonInput(DungeonTextBox dungeonBox, EventHandler onChanged)
        {
            if (dungeonBox == null) return;

            TextBox innerTb = dungeonBox.Controls.OfType<TextBox>().FirstOrDefault();
            if (innerTb != null)
            {
                innerTb.KeyPress -= DecimalInput_KeyPress;
                innerTb.KeyPress += DecimalInput_KeyPress;

                innerTb.Leave -= DecimalInput_Leave;
                innerTb.Leave += DecimalInput_Leave;
            }

            dungeonBox.TextChanged -= onChanged;
            dungeonBox.TextChanged += onChanged;
        }

        private void DecimalInput_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            TextBox tb = sender as TextBox;
            string currentText = tb != null ? tb.Text : string.Empty;
            int selStart = tb != null ? tb.SelectionStart : currentText.Length;
            int selLength = tb != null ? tb.SelectionLength : 0;

            if (e.KeyChar == '.')
            {
                string remainingText = currentText.Remove(selStart, selLength);
                if (remainingText.Contains("."))
                {
                    e.Handled = true;
                }
                return;
            }

            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                return;
            }

            string nextText = currentText.Remove(selStart, selLength).Insert(selStart, e.KeyChar.ToString());
            int dotIndex = nextText.IndexOf('.');
            if (dotIndex >= 0 && nextText.Length - dotIndex - 1 > 2)
            {
                e.Handled = true;
            }
        }

        private void DecimalInput_Leave(object sender, EventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (tb == null || string.IsNullOrWhiteSpace(tb.Text))
                return;

            if (decimal.TryParse(tb.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal val) && val >= 0)
            {
                tb.Text = val.ToString("0.00", CultureInfo.InvariantCulture);
            }
        }

        private void OnPaymentInputChanged(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        private void InitializeDataTableSchema()
        {
            _dataToProcess = new DataTable();
            _dataToProcess.Columns.Add("ProductID", typeof(int));
            _dataToProcess.Columns.Add("ProductName", typeof(string));
            _dataToProcess.Columns.Add("Stocks", typeof(int));
            _dataToProcess.Columns.Add("Capital", typeof(decimal));
            _dataToProcess.Columns.Add("Price", typeof(decimal));

            DataColumn qtyCol = new DataColumn("Quantity", typeof(int));
            qtyCol.AllowDBNull = true;
            qtyCol.DefaultValue = 1;
            _dataToProcess.Columns.Add(qtyCol);
        }

        private void InitializeFormContent()
        {
            if (_action == "Stock-out")
            {
                indicator.BackColor = Color.FromArgb(255, 192, 192);
            }
            else
            {
                indicator.BackColor = Color.FromArgb(192, 255, 192);
            }

            actiontype.Text = _action;
            userorname.Text = GlobalVariables.storedusername;
            dateandtime.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            if (_isPureLaborRepair)
            {
                this.Text = "Repair Service (No Parts)";
            }

            PopulateTransactionTypes();
            transactype.Enabled = !_isPureLaborRepair;

            if (logformgrid.Columns.Count == 0)
            {
                logformgrid.AutoGenerateColumns = true;
            }

            logformgrid.DataSource = _dataToProcess;
            logformgrid.ReadOnly = _isPureLaborRepair;

            ConfigureGridColumns();
            UpdateDeleteButtonState();
            UpdateTransactionUI();
        }

        private void PopulateTransactionTypes()
        {
            transactype.Items.Clear();

            bool isAdmin = string.Equals(_currentUserRole, "Admin", StringComparison.OrdinalIgnoreCase);
            bool isOwner = string.Equals(_currentUserRole, "Owner", StringComparison.OrdinalIgnoreCase);
            bool isStaff = string.Equals(_currentUserRole, "Staff", StringComparison.OrdinalIgnoreCase);
            bool isMechanic = string.Equals(_currentUserRole, "Mechanic", StringComparison.OrdinalIgnoreCase);

            if (string.Equals(_action, "Stock-in", StringComparison.OrdinalIgnoreCase))
            {
                if (isAdmin)
                {
                    transactype.Items.Add("Replenish Stocks");
                    transactype.Items.Add("Customer Returns");
                }
                else if (isOwner)
                {
                    transactype.Items.Add("Replenish Stocks");
                }
                else if (isStaff)
                {
                    transactype.Items.Add("Customer Returns");
                }
            }
            else if (string.Equals(_action, "Stock-out", StringComparison.OrdinalIgnoreCase))
            {
                if (isAdmin)
                {
                    transactype.Items.Add("Retail Checkout");
                    transactype.Items.Add("Damaged / Lost");
                }
                else if (isOwner)
                {
                    transactype.Items.Add("Damaged / Lost");
                }
                else if (isStaff)
                {
                    transactype.Items.Add("Retail Checkout");
                }
                else if (isMechanic)
                {
                    transactype.Items.Add("Repair");
                }
            }

            if (transactype.Items.Count > 0)
            {
                transactype.SelectedIndex = 0;
            }

            transactype.Refresh();
        }

        private void transactype_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateTransactionUI();
            CalculateTotal();
        }

        private void UpdateTransactionUI()
        {
            string selectedType = transactype.SelectedItem?.ToString() ?? string.Empty;
            bool isMechanic = string.Equals(_currentUserRole, "Mechanic", StringComparison.OrdinalIgnoreCase);

            bool isRetailCheckout = string.Equals(selectedType, "Retail Checkout", StringComparison.OrdinalIgnoreCase);
            bool isRepair = string.Equals(selectedType, "Repair", StringComparison.OrdinalIgnoreCase) && isMechanic;

            if (isRetailCheckout || isRepair)
            {
                paymentcard.Visible = true;

                amountlbl.Visible = true;
                amountpaid_txtbox.Visible = true;

                laborlbl.Visible = isRepair;
                laborfee_txtbox.Visible = isRepair;

                if (!isRepair)
                {
                    laborfee_txtbox.Text = string.Empty;
                }
            }
            else
            {
                paymentcard.Visible = false;
                amountlbl.Visible = false;
                amountpaid_txtbox.Visible = false;
                laborlbl.Visible = false;
                laborfee_txtbox.Visible = false;

                amountpaid_txtbox.Text = string.Empty;
                laborfee_txtbox.Text = string.Empty;
                changeduelbl.Text = "PHP 0.00";
            }

            paymentcard.Refresh();
            changeduelbl.Refresh();
        }

        private void ConfigureGridColumns()
        {
            if (logformgrid.Columns.Count == 0)
                return;

            foreach (DataGridViewColumn col in logformgrid.Columns)
            {
                col.ReadOnly = true;
            }

            DataGridViewColumn idCol = FindColumn("ProductID");
            if (idCol != null)
            {
                idCol.HeaderText = "ID";
                idCol.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                idCol.Width = 45;
            }

            DataGridViewColumn nameCol = FindColumn("ProductName");
            if (nameCol != null)
            {
                nameCol.HeaderText = "Name";
            }

            DataGridViewColumn stocksCol = FindColumn("Stocks");
            if (stocksCol != null)
            {
                stocksCol.HeaderText = "Stocks";
                stocksCol.Visible = !_isPureLaborRepair;
            }

            bool canViewCostAndStatus =
                !string.Equals(_currentUserRole, "Staff", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(_currentUserRole, "Mechanic", StringComparison.OrdinalIgnoreCase);

            DataGridViewColumn capitalCol = FindColumn("Capital");
            if (capitalCol != null)
            {
                capitalCol.HeaderText = "Capital (PHP)";
                capitalCol.DefaultCellStyle.Format = "N2";
                capitalCol.Visible = canViewCostAndStatus;
            }

            DataGridViewColumn statusCol = FindColumn("Status");
            if (statusCol != null)
            {
                statusCol.Visible = canViewCostAndStatus;
            }

            DataGridViewColumn priceCol = FindColumn("Price");
            if (priceCol != null)
            {
                priceCol.HeaderText = "Price (PHP)";
                priceCol.DefaultCellStyle.Format = "N2";
            }

            DataGridViewColumn qtyCol = FindColumn("Quantity");
            if (qtyCol != null)
            {
                qtyCol.HeaderText = "Quantity";

                if (_isPureLaborRepair)
                {
                    qtyCol.ReadOnly = true;
                }
                else
                {
                    qtyCol.ReadOnly = false;
                    qtyCol.DefaultCellStyle.BackColor = Color.White;
                    qtyCol.DefaultCellStyle.ForeColor = Color.Black;
                    qtyCol.DefaultCellStyle.SelectionBackColor = Color.White;
                    qtyCol.DefaultCellStyle.SelectionForeColor = Color.Black;
                }
            }
        }

        private DataGridViewColumn FindColumn(string fieldName)
        {
            if (logformgrid.Columns.Contains(fieldName))
                return logformgrid.Columns[fieldName];

            foreach (DataGridViewColumn col in logformgrid.Columns)
            {
                if (string.Equals(col.DataPropertyName, fieldName, StringComparison.OrdinalIgnoreCase))
                    return col;
            }

            return null;
        }

        public void AddItems(DataTable incomingItems)
        {
            if (incomingItems == null || incomingItems.Rows.Count == 0)
                return;

            // Lock pure-labor mode strictly to the single system service item
            if (_isPureLaborRepair && _dataToProcess.Rows.Count >= 1)
                return;

            List<string> stockLimitReached = new List<string>();
            bool hasCapitalCol = incomingItems.Columns.Contains("Capital");

            foreach (DataRow incoming in incomingItems.Rows)
            {
                int productId = Convert.ToInt32(incoming["ProductID"]);
                string productName = incoming["ProductName"].ToString();
                int stocks = Convert.ToInt32(incoming["Stocks"]);
                decimal price = Convert.ToDecimal(incoming["Price"]);
                decimal capital = (hasCapitalCol && incoming["Capital"] != DBNull.Value)
                    ? Convert.ToDecimal(incoming["Capital"])
                    : FetchProductCapital(productId);

                DataRow existingRow = FindProductRow(productId);

                if (existingRow != null)
                {
                    int currentQty = (existingRow["Quantity"] == DBNull.Value)
                        ? 0
                        : Convert.ToInt32(existingRow["Quantity"]);

                    if (_action == "Stock-out" && currentQty + 1 > stocks)
                    {
                        stockLimitReached.Add($"{productName} (Max: {stocks})");
                    }
                    else
                    {
                        existingRow["Quantity"] = currentQty + 1;
                    }
                }
                else
                {
                    _dataToProcess.Rows.Add(productId, productName, stocks, capital, price, 1);
                }

                if (_isPureLaborRepair)
                    break;
            }

            logformgrid.Refresh();
            CalculateTotal();
            UpdateDeleteButtonState();

            if (stockLimitReached.Count > 0)
            {
                MessageBox.Show(
                    "Cannot increment beyond available stock for:\n• " + string.Join("\n• ", stockLimitReached),
                    "Stock Limit Reached",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private decimal FetchProductCapital(int productId)
        {
            try
            {
                DataTable dt = DB.GetTable(
                    "SELECT Capital FROM Products WHERE ProductID = @id",
                    new SqlParameter[] { new SqlParameter("@id", productId) }
                );

                if (dt.Rows.Count > 0 && dt.Rows[0]["Capital"] != DBNull.Value)
                {
                    return Convert.ToDecimal(dt.Rows[0]["Capital"]);
                }
            }
            catch
            {
                // Fallback to 0.00
            }

            return 0.00m;
        }

        private DataRow FindProductRow(int productId)
        {
            foreach (DataRow row in _dataToProcess.Rows)
            {
                if (Convert.ToInt32(row["ProductID"]) == productId)
                {
                    return row;
                }
            }
            return null;
        }

        private void UpdateDeleteButtonState()
        {
            if (_isPureLaborRepair)
            {
                deleterow.Enabled = false;
                return;
            }

            int totalRows = _dataToProcess != null ? _dataToProcess.Rows.Count : 0;
            int selectedCount = logformgrid.SelectedRows.Count;

            deleterow.Enabled = totalRows > 1 && selectedCount > 0 && selectedCount < totalRows;
        }

        private void logformgrid_SelectionChanged(object sender, EventArgs e)
        {
            UpdateDeleteButtonState();
        }

        private void SetupGridStyle()
        {
            Color navySelection = Color.FromArgb(12, 17, 44);

            logformgrid.RowTemplate.Height = 30;
            logformgrid.RowHeadersVisible = false;
            logformgrid.AllowUserToAddRows = false;
            logformgrid.AllowUserToDeleteRows = false;
            logformgrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            logformgrid.MultiSelect = true;

            logformgrid.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            logformgrid.DefaultCellStyle.BackColor = Color.White;
            logformgrid.DefaultCellStyle.ForeColor = Color.Black;
            logformgrid.DefaultCellStyle.SelectionBackColor = navySelection;
            logformgrid.DefaultCellStyle.SelectionForeColor = Color.White;

            logformgrid.RowsDefaultCellStyle.SelectionBackColor = navySelection;
            logformgrid.RowsDefaultCellStyle.SelectionForeColor = Color.White;
            logformgrid.AlternatingRowsDefaultCellStyle.SelectionBackColor = navySelection;
            logformgrid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;

            logformgrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            logformgrid.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            logformgrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            logformgrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            logformgrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.Black;
            logformgrid.EnableHeadersVisualStyles = false;
        }

        private void deleterow_Click(object sender, EventArgs e)
        {
            if (_isPureLaborRepair)
                return;

            int totalRows = _dataToProcess.Rows.Count;
            int selectedCount = logformgrid.SelectedRows.Count;

            if (totalRows <= 1 || selectedCount == 0)
                return;

            if (selectedCount >= totalRows)
            {
                MessageBox.Show("At least one item must remain in the list.", "Cannot Remove All", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (logformgrid.IsCurrentCellInEditMode)
            {
                logformgrid.CancelEdit();
            }

            List<int> indicesToRemove = new List<int>();
            foreach (DataGridViewRow gridRow in logformgrid.SelectedRows)
            {
                if (gridRow.Index >= 0 && gridRow.Index < _dataToProcess.Rows.Count)
                {
                    indicesToRemove.Add(gridRow.Index);
                }
            }

            indicesToRemove.Sort((a, b) => b.CompareTo(a));

            foreach (int index in indicesToRemove)
            {
                _dataToProcess.Rows.RemoveAt(index);
            }

            CalculateTotal();
            UpdateDeleteButtonState();
        }

        private void logformgrid_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewColumn qtyCol = FindColumn("Quantity");
            if (e.RowIndex >= 0 && qtyCol != null && e.ColumnIndex == qtyCol.Index)
            {
                CalculateTotal();
            }
        }

        private void logformgrid_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (logformgrid.IsCurrentCellDirty)
            {
                logformgrid.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void logformgrid_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        //=============================================================
        // Calculation of Totals, Labor Fee, Change Due & Submit State
        //=============================================================
        private void CalculateTotal()
        {
            string selectedType = transactype.SelectedItem?.ToString() ?? string.Empty;

            if (string.IsNullOrEmpty(selectedType))
            {
                total.Text = "Total: PHP 0.00";
                changeduelbl.Text = "PHP 0.00";
                submitbtn.Enabled = false;
                return;
            }

            decimal retailTotal = 0m;
            decimal capitalTotal = 0m;

            foreach (DataRow row in _dataToProcess.Rows)
            {
                string qtyString = row["Quantity"]?.ToString();
                string priceString = row["Price"]?.ToString();
                string capitalString = row["Capital"]?.ToString();

                if (decimal.TryParse(qtyString, out decimal qty) && qty > 0)
                {
                    if (decimal.TryParse(priceString, out decimal price))
                        retailTotal += (qty * price);

                    if (decimal.TryParse(capitalString, out decimal capital))
                        capitalTotal += (qty * capital);
                }
            }

            decimal laborFee = 0m;
            if (laborfee_txtbox.Visible &&
                decimal.TryParse(laborfee_txtbox.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal parsedLabor) &&
                parsedLabor > 0)
            {
                laborFee = parsedLabor;
            }

            decimal grandTotal = 0m;

            if (string.Equals(selectedType, "Customer Returns", StringComparison.OrdinalIgnoreCase))
            {
                grandTotal = retailTotal;
                total.Text = "Refund Amount: PHP " + grandTotal.ToString("N2");
            }
            else if (string.Equals(selectedType, "Damaged / Lost", StringComparison.OrdinalIgnoreCase))
            {
                grandTotal = capitalTotal;
                total.Text = "Loss: PHP " + grandTotal.ToString("N2");
            }
            else if (string.Equals(selectedType, "Replenish Stocks", StringComparison.OrdinalIgnoreCase))
            {
                grandTotal = capitalTotal;
                total.Text = "Additional Capital: PHP " + grandTotal.ToString("N2");
            }
            else if (string.Equals(selectedType, "Repair", StringComparison.OrdinalIgnoreCase))
            {
                grandTotal = retailTotal + laborFee;
                total.Text = "Total: PHP " + grandTotal.ToString("N2");
            }
            else
            {
                grandTotal = retailTotal;
                total.Text = "Total: PHP " + grandTotal.ToString("N2");
            }

            total.Refresh();

            bool hasDescription = !string.IsNullOrWhiteSpace(GetDescriptionText());

            if (paymentcard.Visible)
            {
                bool isValidPaid = decimal.TryParse(amountpaid_txtbox.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal amountPaid);
                bool meetsPureLaborRule = !_isPureLaborRepair || laborFee > 0m;

                if (isValidPaid && amountPaid >= grandTotal && meetsPureLaborRule)
                {
                    decimal change = amountPaid - grandTotal;
                    changeduelbl.Text = "PHP " + change.ToString("N2");
                    submitbtn.Enabled = _dataToProcess.Rows.Count > 0 && hasDescription;
                }
                else
                {
                    changeduelbl.Text = "PHP 0.00";
                    submitbtn.Enabled = false;
                }

                changeduelbl.Refresh();
            }
            else
            {
                changeduelbl.Text = "PHP 0.00";
                submitbtn.Enabled = _dataToProcess.Rows.Count > 0 && hasDescription;
            }
        }

        private void cancelbtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private string MapToDatabaseTransactionType(string uiTransactionType)
        {
            if (string.Equals(uiTransactionType, "Replenish Stocks", StringComparison.OrdinalIgnoreCase))
                return "Replenish";

            if (string.Equals(uiTransactionType, "Customer Returns", StringComparison.OrdinalIgnoreCase))
                return "Return";

            return uiTransactionType;
        }

        //==========================================
        // Event handler for the Submit button click
        //==========================================
        private async void submitbtn_Click(object sender, EventArgs e)
        {
            if (logformgrid.IsCurrentCellInEditMode)
            {
                logformgrid.EndEdit();
            }

            string selectedUiType = transactype.SelectedItem?.ToString() ?? string.Empty;
            if (string.IsNullOrEmpty(selectedUiType))
            {
                MessageBox.Show("Please select a valid transaction type.", "Missing Transaction Type", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string dbTransactionType = MapToDatabaseTransactionType(selectedUiType);

            decimal productRetailTotal = 0m;
            decimal productCapitalTotal = 0m;
            int totalQty = 0;
            List<ReceiptLineItem> receiptItems = new List<ReceiptLineItem>();

            foreach (DataRow row in _dataToProcess.Rows)
            {
                int currentStock = Convert.ToInt32(row["Stocks"]);
                string qtyRaw = row["Quantity"]?.ToString();

                if (!int.TryParse(qtyRaw, out int qtyToProcess) || qtyToProcess <= 0)
                {
                    LogInfoFormNoQuantity noquantity = new LogInfoFormNoQuantity("Please enter a valid quantity for all items!");
                    noquantity.ShowDialog();
                    return;
                }

                if (!_isPureLaborRepair && _action == "Stock-out" && qtyToProcess > currentStock)
                {
                    MessageBox.Show(
                        $"Cannot deduct {qtyToProcess} from {row["ProductName"]}. Only {currentStock} in stock.",
                        "Insufficient Stock",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                int prodId = Convert.ToInt32(row["ProductID"]);
                string prodName = row["ProductName"].ToString();
                decimal rowCapital = Convert.ToDecimal(row["Capital"]);
                decimal rowPrice = Convert.ToDecimal(row["Price"]);

                totalQty += qtyToProcess;
                productCapitalTotal += (rowCapital * qtyToProcess);
                productRetailTotal += (rowPrice * qtyToProcess);
                receiptItems.Add(new ReceiptLineItem
                {
                    ProductId = prodId,
                    ProductName = prodName,
                    Quantity = qtyToProcess,
                    UnitPrice = rowPrice
                });
            }

            decimal laborFee = 0m;
            if (_isPureLaborRepair)
            {
                if (!decimal.TryParse(laborfee_txtbox.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out laborFee) || laborFee <= 0m)
                {
                    MessageBox.Show("Please enter a valid Labor Fee greater than 0.00 for a labor-only repair.", "Labor Fee Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    laborfee_txtbox.Focus();
                    return;
                }
            }
            else if (dbTransactionType == "Repair" && laborfee_txtbox.Visible && !string.IsNullOrWhiteSpace(laborfee_txtbox.Text))
            {
                if (!decimal.TryParse(laborfee_txtbox.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out laborFee) || laborFee < 0)
                {
                    MessageBox.Show("Please enter a valid non-negative Labor Fee.", "Invalid Labor Fee", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    laborfee_txtbox.Focus();
                    return;
                }
            }

            decimal grandTotal = productRetailTotal + laborFee;
            decimal amountPaid = 0m;
            decimal changeDue = 0m;

            if (paymentcard.Visible)
            {
                if (!decimal.TryParse(amountpaid_txtbox.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out amountPaid) || amountPaid < grandTotal)
                {
                    MessageBox.Show("Amount paid is insufficient to cover the total.", "Insufficient Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    amountpaid_txtbox.Focus();
                    return;
                }

                changeDue = amountPaid - grandTotal;
            }

            string notesText = GetDescriptionText();
            if (string.IsNullOrWhiteSpace(notesText))
            {
                MessageBox.Show(
                    "Please enter a description or remarks before submitting this transaction.",
                    "Description Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                description.Focus();
                return;
            }

            string summaryAmountLine;
            if (string.Equals(selectedUiType, "Customer Returns", StringComparison.OrdinalIgnoreCase))
            {
                summaryAmountLine = $"Refund Amount: PHP {productRetailTotal:N2}";
            }
            else if (string.Equals(selectedUiType, "Damaged / Lost", StringComparison.OrdinalIgnoreCase))
            {
                summaryAmountLine = $"Loss (Capital): PHP {productCapitalTotal:N2}";
            }
            else if (string.Equals(selectedUiType, "Replenish Stocks", StringComparison.OrdinalIgnoreCase))
            {
                summaryAmountLine = $"Additional Capital: PHP {productCapitalTotal:N2}";
            }
            else if (string.Equals(selectedUiType, "Repair", StringComparison.OrdinalIgnoreCase))
            {
                summaryAmountLine =
                    $"Items Subtotal: PHP {productRetailTotal:N2}\n" +
                    $"Labor Fee: PHP {laborFee:N2}\n" +
                    $"Grand Total: PHP {grandTotal:N2}";
            }
            else
            {
                summaryAmountLine = $"Total Amount: PHP {grandTotal:N2}";
            }

            string paymentSummary = paymentcard.Visible
                ? $"\nAmount Paid: PHP {amountPaid:N2}\nChange Due: PHP {changeDue:N2}"
                : string.Empty;

            string confirmMessage =
                "Please double-check all items, quantities, amounts, and remarks before proceeding. Posted transactions cannot be edited or deleted directly.\n\n" +
                $"Action: {actiontype.Text}\n" +
                $"Transaction Type: {selectedUiType}\n" +
                $"Items: {_dataToProcess.Rows.Count} (Total Qty: {totalQty})\n" +
                $"{summaryAmountLine}{paymentSummary}\n" +
                $"Description: {notesText}\n\n" +
                "Proceed with this transaction?";

            DialogResult confirmResult = MessageBox.Show(
                confirmMessage,
                "Confirm Transaction",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2
            );

            if (confirmResult != DialogResult.Yes)
                return;

            submitbtn.Enabled = false;
            cancelbtn.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                List<string> queries = new List<string>();
                List<SqlParameter[]> parameterList = new List<SqlParameter[]>();
                DateTime logTimestamp = DateTime.Parse(dateandtime.Text);
                string processedBy = userorname.Text;

                for (int i = 0; i < _dataToProcess.Rows.Count; i++)
                {
                    DataRow row = _dataToProcess.Rows[i];
                    int productId = Convert.ToInt32(row["ProductID"]);
                    int qty = Convert.ToInt32(row["Quantity"]);
                    decimal capital = Convert.ToDecimal(row["Capital"]);
                    decimal price = Convert.ToDecimal(row["Price"]);

                    bool isRevenueOrRefund = dbTransactionType == "Retail Checkout" ||
                                             dbTransactionType == "Repair" ||
                                             dbTransactionType == "Return";

                    // LaborFee and GrandPrice are stored ONLY on the first row (i == 0) of the batch
                    decimal rowLaborFee = (dbTransactionType == "Repair" && i == 0) ? laborFee : 0.00m;
                    decimal rowTotalPrice = isRevenueOrRefund ? (price * qty) : 0.00m;
                    decimal rowGrandPrice = (isRevenueOrRefund && i == 0) ? grandTotal : 0.00m;

                    // Skip stock deduction for pure-labor repairs so the hidden system item stays at 0 stocks
                    if (!_isPureLaborRepair)
                    {
                        string updateQuery = (_action == "Stock-in")
                            ? "UPDATE Products SET Stocks = Stocks + @qty WHERE ProductID = @id"
                            : "UPDATE Products SET Stocks = Stocks - @qty WHERE ProductID = @id";

                        queries.Add(updateQuery);
                        parameterList.Add(new SqlParameter[]
                        {
                            new SqlParameter("@qty", qty),
                            new SqlParameter("@id", productId)
                        });
                    }

                    string logQuery = @"INSERT INTO Logs 
                                        (UserID, ProductID, ActionType, TransactionType, Quantity, Capital, UnitPrice, LaborFee, TotalPrice, GrandPrice, LogDate, LogDescription, BatchID) 
                                        VALUES 
                                        (@uid, @pid, @action, @transtype, @qty, @capital, @uprice, @laborfee, @totalprice, @grandprice, @date, @desc, @batchid)";

                    queries.Add(logQuery);
                    parameterList.Add(new SqlParameter[]
                    {
                        new SqlParameter("@uid", GlobalVariables.storeduserid),
                        new SqlParameter("@pid", productId),
                        new SqlParameter("@action", actiontype.Text),
                        new SqlParameter("@transtype", dbTransactionType),
                        new SqlParameter("@qty", qty),
                        new SqlParameter("@capital", capital),
                        new SqlParameter("@uprice", price),
                        new SqlParameter("@laborfee", rowLaborFee),
                        new SqlParameter("@totalprice", rowTotalPrice),
                        new SqlParameter("@grandprice", rowGrandPrice),
                        new SqlParameter("@date", logTimestamp),
                        new SqlParameter("@desc", notesText),
                        new SqlParameter("@batchid", _currentBatchID)
                    });
                }

                bool success = await Task.Run(() => DB.ExecuteTransaction(queries.ToArray(), parameterList.ToArray()));

                if (success)
                {
                    if (dbTransactionType == "Retail Checkout" || dbTransactionType == "Repair")
                    {
                        string pdfPath = await Task.Run(() => GenerateReceiptPdfWithIText(
                            dbTransactionType,
                            processedBy,
                            notesText,
                            logTimestamp,
                            receiptItems,
                            productRetailTotal,
                            laborFee,
                            grandTotal,
                            amountPaid,
                            changeDue
                        ));

                        if (!string.IsNullOrEmpty(pdfPath) && File.Exists(pdfPath))
                        {
                            Process.Start(new ProcessStartInfo(pdfPath) { UseShellExecute = true });
                        }
                    }

                    TransacSuccess sucess = new TransacSuccess("Transaction Successful!");
                    sucess.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Transaction failed and was rolled back.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error processing transaction: " + ex.Message, "Transaction Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!this.IsDisposed)
                {
                    Cursor = Cursors.Default;
                    cancelbtn.Enabled = true;
                    CalculateTotal();
                }
            }
        }

        //====================================================================
        // Resolve Project Root 'Receipts' Folder (Creates if Missing)
        //====================================================================
        private string GetReceiptsFolderPath()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            DirectoryInfo dir = new DirectoryInfo(baseDir);

            // Walk up to 3 levels to locate the project root folder (.csproj) when running from bin\Debug
            for (int i = 0; i < 3 && dir != null; i++)
            {
                if (dir.GetFiles("*.csproj").Length > 0)
                {
                    string projectReceipts = IOPath.Combine(dir.FullName, "Receipts");
                    Directory.CreateDirectory(projectReceipts);
                    return projectReceipts;
                }
                dir = dir.Parent;
            }

            // Fallback to application root directory when deployed
            string appReceipts = IOPath.Combine(baseDir, "Receipts");
            Directory.CreateDirectory(appReceipts);
            return appReceipts;
        }

        //====================================================================
        // iText 7 Full-Page Receipt Generator (Runs Off UI Thread)
        //====================================================================
        private string GenerateReceiptPdfWithIText(
            string transactionType,
            string processedBy,
            string notesText,
            DateTime timestamp,
            List<ReceiptLineItem> items,
            decimal itemsSubtotal,
            decimal laborFee,
            decimal grandTotal,
            decimal amountPaid,
            decimal changeDue)
        {
            try
            {
                string receiptsFolder = GetReceiptsFolderPath();
                string batchRef = $"{timestamp:yyyyMMdd}-{_currentBatchID.ToString().Substring(0, 5).ToUpperInvariant()}";
                string fileName = $"Receipt_{batchRef}_{timestamp:HHmmss}.pdf";
                string pdfPath = IOPath.Combine(receiptsFolder, fileName);

                DeviceRgb navyColor = new DeviceRgb(12, 17, 44);
                DeviceRgb softFill = new DeviceRgb(245, 247, 250);
                DeviceRgb borderGray = new DeviceRgb(210, 215, 224);
                DeviceRgb mutedText = new DeviceRgb(95, 102, 114);

                PdfFont regularFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
                PdfFont boldFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);

                using (PdfWriter writer = new PdfWriter(pdfPath))
                using (PdfDocument pdfDoc = new PdfDocument(writer))
                using (Document document = new Document(pdfDoc, PageSize.A4))
                {
                    document.SetMargins(32, 32, 32, 32);

                    // 1. Full-Width Navy Header Banner
                    Table headerTable = new Table(UnitValue.CreatePercentArray(new float[] { 65f, 35f }))
                        .UseAllAvailableWidth()
                        .SetMarginBottom(16);

                    Cell shopCell = new Cell()
                        .SetBackgroundColor(navyColor)
                        .SetBorder(Border.NO_BORDER)
                        .SetPadding(16);
                    shopCell.Add(new Paragraph("ALVIN'S BIKE REPAIR SHOP")
                        .SetFont(boldFont)
                        .SetFontSize(16)
                        .SetFontColor(ColorConstants.WHITE)
                        .SetMarginBottom(3));
                    shopCell.Add(new Paragraph("50 E. Abello, Marikina City, Metro Manila")
                        .SetFont(regularFont)
                        .SetFontSize(9.5f)
                        .SetFontColor(new DeviceRgb(210, 218, 232))
                        .SetMarginBottom(0));

                    Cell badgeCell = new Cell()
                        .SetBackgroundColor(navyColor)
                        .SetBorder(Border.NO_BORDER)
                        .SetPadding(16)
                        .SetTextAlignment(TextAlignment.RIGHT)
                        .SetVerticalAlignment(VerticalAlignment.MIDDLE);
                    badgeCell.Add(new Paragraph("POS OFFICIAL RECEIPT")
                        .SetFont(boldFont)
                        .SetFontSize(12)
                        .SetFontColor(ColorConstants.WHITE)
                        .SetMarginBottom(3));
                    badgeCell.Add(new Paragraph($"Receipt #: {batchRef}")
                        .SetFont(regularFont)
                        .SetFontSize(9.5f)
                        .SetFontColor(new DeviceRgb(210, 218, 232))
                        .SetMarginBottom(0));

                    headerTable.AddCell(shopCell);
                    headerTable.AddCell(badgeCell);
                    document.Add(headerTable);

                    // 2. Full-Width Transaction Metadata Grid
                    Table metaTable = new Table(UnitValue.CreatePercentArray(new float[] { 50f, 50f }))
                        .UseAllAvailableWidth()
                        .SetMarginBottom(16);

                    Cell leftMeta = new Cell()
                        .SetBackgroundColor(softFill)
                        .SetBorder(new SolidBorder(borderGray, 0.75f))
                        .SetPadding(12);
                    leftMeta.Add(CreateMetaLine("Batch Reference:", batchRef, boldFont, regularFont));
                    leftMeta.Add(CreateMetaLine("Date & Time:", timestamp.ToString("MMMM dd, yyyy  hh:mm:ss tt"), boldFont, regularFont));
                    leftMeta.Add(CreateMetaLine("Transaction Type:", transactionType.ToUpperInvariant(), boldFont, regularFont));

                    Cell rightMeta = new Cell()
                        .SetBackgroundColor(softFill)
                        .SetBorder(new SolidBorder(borderGray, 0.75f))
                        .SetPadding(12);
                    rightMeta.Add(CreateMetaLine("Processed By:", string.IsNullOrWhiteSpace(processedBy) ? "Staff" : processedBy, boldFont, regularFont));
                    rightMeta.Add(CreateMetaLine("Payment Status:", "PAID (CASH / COUNTER)", boldFont, regularFont));
                    rightMeta.Add(CreateMetaLine("Remarks / Notes:", string.IsNullOrWhiteSpace(notesText) ? "None" : notesText, boldFont, regularFont));

                    metaTable.AddCell(leftMeta);
                    metaTable.AddCell(rightMeta);
                    document.Add(metaTable);

                    // 3. Full-Width Itemized Products Table
                    Table itemsTable = new Table(UnitValue.CreatePercentArray(new float[] { 8f, 44f, 10f, 19f, 19f }))
                        .UseAllAvailableWidth()
                        .SetMarginBottom(18);

                    string[] headers = { "#", "ITEM DESCRIPTION", "QTY", "UNIT PRICE", "AMOUNT" };
                    TextAlignment[] alignments =
                    {
                        TextAlignment.CENTER,
                        TextAlignment.LEFT,
                        TextAlignment.CENTER,
                        TextAlignment.RIGHT,
                        TextAlignment.RIGHT
                    };

                    for (int h = 0; h < headers.Length; h++)
                    {
                        Cell hCell = new Cell()
                            .SetBackgroundColor(navyColor)
                            .SetBorder(new SolidBorder(navyColor, 0.75f))
                            .SetPaddingTop(9)
                            .SetPaddingBottom(9)
                            .SetPaddingLeft(8)
                            .SetPaddingRight(8)
                            .SetTextAlignment(alignments[h]);

                        hCell.Add(new Paragraph(headers[h])
                            .SetFont(boldFont)
                            .SetFontSize(9.5f)
                            .SetFontColor(ColorConstants.WHITE)
                            .SetMarginBottom(0));

                        itemsTable.AddHeaderCell(hCell);
                    }

                    for (int idx = 0; idx < items.Count; idx++)
                    {
                        ReceiptLineItem item = items[idx];
                        DeviceRgb rowBg = (idx % 2 == 1) ? softFill : new DeviceRgb(255, 255, 255);

                        itemsTable.AddCell(CreateItemCell((idx + 1).ToString(), regularFont, rowBg, borderGray, TextAlignment.CENTER));
                        itemsTable.AddCell(CreateItemCell(item.ProductName, boldFont, rowBg, borderGray, TextAlignment.LEFT));
                        itemsTable.AddCell(CreateItemCell(item.Quantity.ToString(), regularFont, rowBg, borderGray, TextAlignment.CENTER));
                        itemsTable.AddCell(CreateItemCell($"PHP {item.UnitPrice:N2}", regularFont, rowBg, borderGray, TextAlignment.RIGHT));
                        itemsTable.AddCell(CreateItemCell($"PHP {item.LineTotal:N2}", boldFont, rowBg, borderGray, TextAlignment.RIGHT));
                    }

                    document.Add(itemsTable);

                    // 4. Full-Width Lower Section: Sign-off Box (Left) + Payment Summary Card (Right)
                    Table bottomSection = new Table(UnitValue.CreatePercentArray(new float[] { 50f, 50f }))
                        .UseAllAvailableWidth()
                        .SetMarginBottom(20);

                    Cell signOffCell = new Cell()
                        .SetBorder(new SolidBorder(borderGray, 0.75f))
                        .SetPadding(14)
                        .SetVerticalAlignment(VerticalAlignment.BOTTOM);

                    signOffCell.Add(new Paragraph("ACKNOWLEDGMENT")
                        .SetFont(boldFont)
                        .SetFontSize(9)
                        .SetFontColor(navyColor)
                        .SetMarginBottom(6));
                    signOffCell.Add(new Paragraph("Please present this official receipt for issues or service follow-up within 7 days of purchase.")
                        .SetFont(regularFont)
                        .SetFontSize(8.5f)
                        .SetFontColor(mutedText)
                        .SetMarginBottom(28));
                    signOffCell.Add(new Paragraph("________________________________________")
                        .SetFont(regularFont)
                        .SetFontSize(9)
                        .SetTextAlignment(TextAlignment.CENTER)
                        .SetMarginBottom(2));
                    signOffCell.Add(new Paragraph("Authorized Representative Signature")
                        .SetFont(regularFont)
                        .SetFontSize(8)
                        .SetFontColor(mutedText)
                        .SetTextAlignment(TextAlignment.CENTER)
                        .SetMarginBottom(0));

                    Cell summaryWrapper = new Cell()
                        .SetBorder(new SolidBorder(borderGray, 0.75f))
                        .SetPadding(0);

                    Table totalsTable = new Table(UnitValue.CreatePercentArray(new float[] { 55f, 45f }))
                        .UseAllAvailableWidth();

                    AddSummaryRow(totalsTable, "Items Subtotal:", $"PHP {itemsSubtotal:N2}", regularFont, regularFont, false, navyColor, borderGray);

                    if (transactionType == "Repair")
                    {
                        AddSummaryRow(totalsTable, "Repair Labor Fee:", $"PHP {laborFee:N2}", regularFont, regularFont, false, navyColor, borderGray);
                    }

                    AddSummaryRow(totalsTable, "TOTAL AMOUNT DUE:", $"PHP {grandTotal:N2}", boldFont, boldFont, true, navyColor, borderGray);
                    AddSummaryRow(totalsTable, "Amount Paid:", $"PHP {amountPaid:N2}", regularFont, boldFont, false, navyColor, borderGray);
                    AddSummaryRow(totalsTable, "Change Due:", $"PHP {changeDue:N2}", boldFont, boldFont, false, navyColor, borderGray);

                    summaryWrapper.Add(totalsTable);

                    bottomSection.AddCell(signOffCell);
                    bottomSection.AddCell(summaryWrapper);
                    document.Add(bottomSection);

                    // 5. Full-Width Footer Banner
                    Paragraph footer = new Paragraph("Thank you for choosing Alvin's Bike Repair Shop! Ride safe.")
                        .SetFont(boldFont)
                        .SetFontSize(9.5f)
                        .SetFontColor(navyColor)
                        .SetTextAlignment(TextAlignment.CENTER)
                        .SetPaddingTop(10)
                        .SetBorderTop(new SolidBorder(borderGray, 0.75f));
                    document.Add(footer);
                }

                return pdfPath;
            }
            catch (Exception ex)
            {
                this.BeginInvoke(new Action(() =>
                {
                    MessageBox.Show(
                        "Transaction was saved, but the receipt PDF could not be generated: " + ex.Message,
                        "Receipt Warning",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }));
                return null;
            }
        }

        private Paragraph CreateMetaLine(string label, string value, PdfFont boldFont, PdfFont regularFont)
        {
            Paragraph p = new Paragraph()
                .SetFontSize(9)
                .SetMarginBottom(4);
            p.Add(new Text(label + " ").SetFont(boldFont).SetFontColor(new DeviceRgb(12, 17, 44)));
            p.Add(new Text(value).SetFont(regularFont).SetFontColor(ColorConstants.BLACK));
            return p;
        }

        private Cell CreateItemCell(string text, PdfFont font, DeviceRgb bgColor, DeviceRgb borderColor, TextAlignment align)
        {
            Cell cell = new Cell()
                .SetBackgroundColor(bgColor)
                .SetBorder(new SolidBorder(borderColor, 0.5f))
                .SetPaddingTop(8)
                .SetPaddingBottom(8)
                .SetPaddingLeft(8)
                .SetPaddingRight(8)
                .SetTextAlignment(align);

            cell.Add(new Paragraph(text)
                .SetFont(font)
                .SetFontSize(9.5f)
                .SetMarginBottom(0));

            return cell;
        }

        private void AddSummaryRow(
            Table table,
            string label,
            string amount,
            PdfFont labelFont,
            PdfFont valueFont,
            bool isHighlighted,
            DeviceRgb navyColor,
            DeviceRgb borderColor)
        {
            DeviceRgb bg = isHighlighted ? navyColor : new DeviceRgb(255, 255, 255);
            iText.Kernel.Colors.Color fg = isHighlighted ? ColorConstants.WHITE : ColorConstants.BLACK;
            float fontSize = isHighlighted ? 10.5f : 9.5f;

            Cell leftCell = new Cell()
                .SetBackgroundColor(bg)
                .SetBorder(new SolidBorder(borderColor, 0.5f))
                .SetPadding(9)
                .SetTextAlignment(TextAlignment.LEFT);
            leftCell.Add(new Paragraph(label).SetFont(labelFont).SetFontSize(fontSize).SetFontColor(fg).SetMarginBottom(0));

            Cell rightCell = new Cell()
                .SetBackgroundColor(bg)
                .SetBorder(new SolidBorder(borderColor, 0.5f))
                .SetPadding(9)
                .SetTextAlignment(TextAlignment.RIGHT);
            rightCell.Add(new Paragraph(amount).SetFont(valueFont).SetFontSize(fontSize).SetFontColor(fg).SetMarginBottom(0));

            table.AddCell(leftCell);
            table.AddCell(rightCell);
        }

        //===============================================
        // Block non-number inputs in the Quantity column
        //===============================================
        private void logformgrid_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (_isPureLaborRepair)
                return;

            DataGridViewColumn qtyCol = FindColumn("Quantity");
            if (logformgrid.CurrentCell != null && qtyCol != null && logformgrid.CurrentCell.ColumnIndex == qtyCol.Index)
            {
                TextBox tb = e.Control as TextBox;
                if (tb != null)
                {
                    tb.KeyPress -= QuantityCell_KeyPress;
                    tb.KeyPress += QuantityCell_KeyPress;
                }
            }
        }

        private void QuantityCell_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void LogInforForm_Click(object sender, EventArgs e)
        {

        }
    }
}