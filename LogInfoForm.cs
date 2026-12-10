using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Capstone_Montalan
{
    public partial class LogInfoForm : Form
    {
        private DataTable _dataToProcess;
        private string _action;
        private Guid _currentBatchID;

        public string CurrentAction => _action;

        public LogInfoForm(DataTable data, string action)
        {
            InitializeComponent();
            SetupGridStyle();

            _currentBatchID = Guid.NewGuid();
            _action = action;

            InitializeDataTableSchema();
            InitializeFormContent();
            this.Load += (s, e) => ConfigureGridColumns();

            // Ensure deleterow and DataError handlers are wired cleanly
            deleterow.Click -= deleterow_Click;
            deleterow.Click += deleterow_Click;
            logformgrid.SelectionChanged -= logformgrid_SelectionChanged;
            logformgrid.SelectionChanged += logformgrid_SelectionChanged;
            logformgrid.DataError -= logformgrid_DataError;
            logformgrid.DataError += logformgrid_DataError;

            AddItems(data);
        }

        private void InitializeDataTableSchema()
        {
            _dataToProcess = new DataTable();
            _dataToProcess.Columns.Add("ProductID", typeof(int));
            _dataToProcess.Columns.Add("ProductName", typeof(string));
            _dataToProcess.Columns.Add("Stocks", typeof(int));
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
                indicator.BackColor = Color.FromArgb(255, 192, 192); // Light Red
            }
            else
            {
                indicator.BackColor = Color.FromArgb(192, 255, 192); // Light Green
            }

            actiontype.Text = _action;
            userorname.Text = GlobalVariables.storedusername;
            dateandtime.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            if (logformgrid.Columns.Count == 0)
            {
                logformgrid.AutoGenerateColumns = true;
            }

            logformgrid.DataSource = _dataToProcess;
            logformgrid.ReadOnly = false;

            ConfigureGridColumns();
            UpdateDeleteButtonState();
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
                qtyCol.ReadOnly = false;
                qtyCol.DefaultCellStyle.BackColor = Color.White;
                qtyCol.DefaultCellStyle.ForeColor = Color.Black;
                qtyCol.DefaultCellStyle.SelectionBackColor = Color.White;
                qtyCol.DefaultCellStyle.SelectionForeColor = Color.Black;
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

            List<string> stockLimitReached = new List<string>();

            foreach (DataRow incoming in incomingItems.Rows)
            {
                int productId = Convert.ToInt32(incoming["ProductID"]);
                string productName = incoming["ProductName"].ToString();
                int stocks = Convert.ToInt32(incoming["Stocks"]);
                decimal price = Convert.ToDecimal(incoming["Price"]);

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
                    _dataToProcess.Rows.Add(productId, productName, stocks, price, 1);
                }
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
        // Calculation of the total based on Quantity and Price columns
        //=============================================================
        private void CalculateTotal()
        {
            decimal grandTotal = 0;

            foreach (DataRow row in _dataToProcess.Rows)
            {
                string qtyString = row["Quantity"]?.ToString();
                string priceString = row["Price"]?.ToString();

                if (decimal.TryParse(qtyString, out decimal qty) && decimal.TryParse(priceString, out decimal price))
                {
                    grandTotal += (qty * price);
                }
            }

            total.Text = "Total: PHP " + grandTotal.ToString("N2");
        }

        private void cancelbtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //==========================================
        // Event handler for the Submit button click
        //==========================================
        private void submitbtn_Click(object sender, EventArgs e)
        {
            if (logformgrid.IsCurrentCellInEditMode)
            {
                logformgrid.EndEdit();
            }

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

                if (_action == "Stock-out" && qtyToProcess > currentStock)
                {
                    MessageBox.Show(
                        $"Cannot deduct {qtyToProcess} from {row["ProductName"]}. Only {currentStock} in stock.",
                        "Insufficient Stock",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }
            }

            List<string> queries = new List<string>();
            List<SqlParameter[]> parameterList = new List<SqlParameter[]>();
            DateTime logTimestamp = DateTime.Parse(dateandtime.Text);

            foreach (DataRow row in _dataToProcess.Rows)
            {
                int productId = Convert.ToInt32(row["ProductID"]);
                int qty = Convert.ToInt32(row["Quantity"]);
                decimal price = Convert.ToDecimal(row["Price"]);

                string updateQuery = (_action == "Stock-in")
                    ? "UPDATE Products SET Stocks = Stocks + @qty WHERE ProductID = @id"
                    : "UPDATE Products SET Stocks = Stocks - @qty WHERE ProductID = @id";

                queries.Add(updateQuery);
                parameterList.Add(new SqlParameter[]
                {
                    new SqlParameter("@qty", qty),
                    new SqlParameter("@id", productId)
                });

                string logQuery = @"INSERT INTO Logs (UserID, ProductID, ActionType, Quantity, UnitPrice, LogDate, LogDescription, BatchID) 
                                    VALUES (@uid, @pid, @action, @qty, @uprice, @date, @desc, @batchid)";

                queries.Add(logQuery);
                parameterList.Add(new SqlParameter[]
                {
                    new SqlParameter("@uid", GlobalVariables.storeduserid),
                    new SqlParameter("@pid", productId),
                    new SqlParameter("@action", actiontype.Text),
                    new SqlParameter("@qty", qty),
                    new SqlParameter("@uprice", price),
                    new SqlParameter("@date", logTimestamp),
                    new SqlParameter("@desc", description.Text),
                    new SqlParameter("@batchid", _currentBatchID)
                });
            }

            bool success = DB.ExecuteTransaction(queries.ToArray(), parameterList.ToArray());

            if (success)
            {
                TransacSuccess sucess = new TransacSuccess("Transaction Successful!");
                sucess.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Transaction failed and was rolled back.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //===============================================
        // Block non-number inputs in the Quantity column
        //===============================================
        private void logformgrid_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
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
    }
}