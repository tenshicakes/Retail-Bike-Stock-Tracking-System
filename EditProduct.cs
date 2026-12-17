using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Capstone_Montalan
{
    public partial class EditProduct : Form
    {
        private const string SystemServiceProductName = "Repair Service (No Parts)";
        private TextBox _activeNumericTextBox = null;

        public EditProduct(DataGridViewSelectedRowCollection selectedRows)
        {
            InitializeComponent();
            SetupGridStyle();
            LoadSelectedDataToGrid(selectedRows);
            ValidateSaveButtonState();
        }

        private void SetupGridStyle()
        {
            editproductsgrid.BackgroundColor = Color.White;
            editproductsgrid.BorderStyle = BorderStyle.None;
            editproductsgrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            editproductsgrid.RowHeadersVisible = false;
            editproductsgrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            editproductsgrid.AllowUserToAddRows = false;

            editproductsgrid.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            editproductsgrid.DefaultCellStyle.BackColor = Color.White;
            editproductsgrid.DefaultCellStyle.ForeColor = Color.Black;
            editproductsgrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(12, 17, 44);
            editproductsgrid.DefaultCellStyle.SelectionForeColor = Color.White;

            editproductsgrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            editproductsgrid.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            editproductsgrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            editproductsgrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            editproductsgrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.Black;

            editproductsgrid.EnableHeadersVisualStyles = false;
            editproductsgrid.RowTemplate.Height = 40;
            editproductsgrid.Columns.Clear();

            editproductsgrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductID",
                HeaderText = "Product ID",
                ReadOnly = true,
                Visible = false
            });

            editproductsgrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductName",
                HeaderText = "Product Name",
                FillWeight = 135f
            });

            DataGridViewComboBoxColumn catCol = new DataGridViewComboBoxColumn
            {
                Name = "Category",
                HeaderText = "Category",
                FillWeight = 95f
            };
            catCol.Items.AddRange("Whole Bikes", "Bike Parts", "Accessories");
            catCol.FlatStyle = FlatStyle.Flat;
            editproductsgrid.Columns.Add(catCol);

            DataGridViewComboBoxColumn subCatCol = new DataGridViewComboBoxColumn
            {
                Name = "SubCategory",
                HeaderText = "SubCategory",
                FillWeight = 100f
            };
            subCatCol.FlatStyle = FlatStyle.Flat;
            editproductsgrid.Columns.Add(subCatCol);

            DataGridViewTextBoxColumn capitalCol = new DataGridViewTextBoxColumn
            {
                Name = "Capital",
                HeaderText = "Capital (PHP)",
                FillWeight = 80f
            };
            capitalCol.DefaultCellStyle.Format = "0.00";
            editproductsgrid.Columns.Add(capitalCol);

            DataGridViewTextBoxColumn priceCol = new DataGridViewTextBoxColumn
            {
                Name = "Price",
                HeaderText = "Price (PHP)",
                FillWeight = 80f
            };
            priceCol.DefaultCellStyle.Format = "0.00";
            editproductsgrid.Columns.Add(priceCol);

            DataGridViewTextBoxColumn currentStocksCol = new DataGridViewTextBoxColumn
            {
                Name = "Stocks",
                HeaderText = "Current Stocks",
                ReadOnly = true,
                Visible = true,
                FillWeight = 70f
            };
            currentStocksCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            currentStocksCol.DefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
            currentStocksCol.DefaultCellStyle.ForeColor = Color.FromArgb(70, 75, 85);
            editproductsgrid.Columns.Add(currentStocksCol);

            DataGridViewTextBoxColumn stockCorrectionCol = new DataGridViewTextBoxColumn
            {
                Name = "StockCorrection",
                HeaderText = "Stock Correction",
                ReadOnly = false,
                Visible = true,
                FillWeight = 75f
            };
            stockCorrectionCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            editproductsgrid.Columns.Add(stockCorrectionCol);

            editproductsgrid.EditingControlShowing += editproductsgrid_EditingControlShowing;
            editproductsgrid.CellValueChanged += editproductsgrid_CellValueChanged;
            editproductsgrid.CellEndEdit += editproductsgrid_CellEndEdit;
            editproductsgrid.DataError += editproductsgrid_DataError;
        }

        private void LoadSelectedDataToGrid(DataGridViewSelectedRowCollection selectedRows)
        {
            bool hasCapitalCol = editproductsgrid.Columns.Contains("Capital");

            foreach (DataGridViewRow sourceRow in selectedRows)
            {
                string sourceName = sourceRow.Cells["ProductName"].Value?.ToString() ?? string.Empty;
                if (string.Equals(sourceName.Trim(), SystemServiceProductName, StringComparison.OrdinalIgnoreCase))
                    continue;

                int rowIndex = editproductsgrid.Rows.Add();
                DataGridViewRow newRow = editproductsgrid.Rows[rowIndex];

                int productId = Convert.ToInt32(sourceRow.Cells["ProductID"].Value);
                string cat = sourceRow.Cells["Category"].Value?.ToString() ?? "";
                string subCat = sourceRow.Cells["SubCategory"].Value?.ToString() ?? "";
                DataGridViewComboBoxCell subCell = (DataGridViewComboBoxCell)newRow.Cells["SubCategory"];
                PopulateSubCategoryCell(subCell, cat);

                decimal capitalVal = 0.00m;
                if (sourceRow.DataGridView != null && sourceRow.DataGridView.Columns.Contains("Capital") && sourceRow.Cells["Capital"].Value != null)
                {
                    decimal.TryParse(sourceRow.Cells["Capital"].Value.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out capitalVal);
                }
                else
                {
                    capitalVal = FetchProductCapital(productId);
                }

                decimal priceVal = 0.00m;
                if (sourceRow.Cells["Price"].Value != null)
                {
                    decimal.TryParse(sourceRow.Cells["Price"].Value.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out priceVal);
                }

                int stockVal = 0;
                if (sourceRow.Cells["Stocks"].Value != null)
                {
                    int.TryParse(sourceRow.Cells["Stocks"].Value.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out stockVal);
                }

                newRow.Cells["ProductID"].Value = productId;
                newRow.Cells["ProductName"].Value = sourceRow.Cells["ProductName"].Value;
                newRow.Cells["Category"].Value = cat;
                newRow.Cells["SubCategory"].Value = subCat;
                if (hasCapitalCol)
                {
                    newRow.Cells["Capital"].Value = capitalVal.ToString("0.00", CultureInfo.InvariantCulture);
                }
                newRow.Cells["Price"].Value = priceVal.ToString("0.00", CultureInfo.InvariantCulture);
                newRow.Cells["Stocks"].Value = stockVal;
                newRow.Cells["StockCorrection"].Value = stockVal.ToString(CultureInfo.InvariantCulture);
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

        private void PopulateSubCategoryCell(DataGridViewComboBoxCell cell, string category)
        {
            cell.Items.Clear();

            switch (category)
            {
                case "Whole Bikes":
                    cell.Items.AddRange("Mountain Bikes", "Road Bikes", "Fixie Bikes", "Gravel Bikes", "Kids Bikes", "Folding Bikes", "BMX Bikes", "Electric Bikes", "Fat Bikes");
                    break;
                case "Bike Parts":
                    cell.Items.AddRange("Framesets", "Cockpit", "Wheelsets", "Drivetrain", "Braking System", "Miscellaneous");
                    break;
                case "Accessories":
                    cell.Items.AddRange("Safety Gear", "Bike Attachments", "Security", "Storage", "Maintenance", "Miscellaneous");
                    break;
            }
        }

        private void editproductsgrid_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            // Detach all numeric handlers first because WinForms reuses the editing TextBox across columns
            if (_activeNumericTextBox != null)
            {
                _activeNumericTextBox.KeyPress -= DecimalTextBox_KeyPress;
                _activeNumericTextBox.TextChanged -= DecimalTextBox_TextChanged;
                _activeNumericTextBox.KeyPress -= IntegerTextBox_KeyPress;
                _activeNumericTextBox.TextChanged -= IntegerTextBox_TextChanged;
                _activeNumericTextBox = null;
            }

            if (e.Control is ComboBox combo)
            {
                combo.FlatStyle = FlatStyle.Flat;
                combo.BackColor = Color.White;
                combo.ForeColor = Color.Black;
                combo.Font = new Font("Segoe UI", 12, FontStyle.Regular);
                combo.DrawMode = DrawMode.OwnerDrawFixed;
                combo.DrawItem -= ComboBox_DrawItem;
                combo.DrawItem += ComboBox_DrawItem;

                if (editproductsgrid.CurrentCell.OwningColumn.Name == "SubCategory")
                {
                    string currentCategory = editproductsgrid.CurrentRow.Cells["Category"].Value?.ToString() ?? "";
                    combo.Items.Clear();

                    switch (currentCategory)
                    {
                        case "Whole Bikes":
                            combo.Items.AddRange(new object[] { "Mountain Bikes", "Road Bikes", "Fixie Bikes", "Gravel Bikes", "Kids Bikes", "Folding Bikes", "BMX Bikes", "Electric Bikes", "Fat Bikes" });
                            break;
                        case "Bike Parts":
                            combo.Items.AddRange(new object[] { "Framesets", "Cockpit", "Wheelsets", "Drivetrain", "Braking System", "Miscellaneous" });
                            break;
                        case "Accessories":
                            combo.Items.AddRange(new object[] { "Safety Gear", "Bike Attachments", "Security", "Storage", "Maintenance", "Miscellaneous" });
                            break;
                    }
                }
            }

            string colName = editproductsgrid.CurrentCell.OwningColumn.Name;
            if ((colName == "Price" || colName == "Capital") && e.Control is TextBox tb)
            {
                _activeNumericTextBox = tb;
                tb.KeyPress += DecimalTextBox_KeyPress;
                tb.TextChanged += DecimalTextBox_TextChanged;
            }
            else if (colName == "StockCorrection" && e.Control is TextBox intTb)
            {
                _activeNumericTextBox = intTb;
                intTb.KeyPress += IntegerTextBox_KeyPress;
                intTb.TextChanged += IntegerTextBox_TextChanged;
            }
        }

        private void editproductsgrid_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string colName = editproductsgrid.Columns[e.ColumnIndex].Name;
            if (colName == "Category")
            {
                string newCategory = editproductsgrid.Rows[e.RowIndex].Cells["Category"].Value?.ToString() ?? "";

                DataGridViewComboBoxCell subCell = (DataGridViewComboBoxCell)editproductsgrid.Rows[e.RowIndex].Cells["SubCategory"];
                PopulateSubCategoryCell(subCell, newCategory);

                editproductsgrid.Rows[e.RowIndex].Cells["SubCategory"].Value = null;
            }
            else if (colName == "Capital" || colName == "Price" || colName == "StockCorrection")
            {
                ValidateSaveButtonState();
            }
        }

        private void editproductsgrid_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string colName = editproductsgrid.Columns[e.ColumnIndex].Name;
            if (colName == "Capital" || colName == "Price")
            {
                object cellVal = editproductsgrid.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
                string normalized = NormalizeDecimalString(cellVal?.ToString() ?? "");
                editproductsgrid.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = normalized;
                ValidateSaveButtonState();
            }
            else if (colName == "StockCorrection")
            {
                object cellVal = editproductsgrid.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
                string normalized = NormalizeIntegerString(cellVal?.ToString() ?? "");
                editproductsgrid.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = normalized;
                ValidateSaveButtonState();
            }
        }

        private void editproductsgrid_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        private void DecimalTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            TextBox tb = sender as TextBox;
            if (tb == null) return;

            string currentText = tb.Text;
            int selStart = tb.SelectionStart;
            int selLength = tb.SelectionLength;

            if (e.KeyChar == '.')
            {
                string remaining = currentText.Remove(selStart, selLength);
                if (remaining.Contains("."))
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

            // Enforce maximum of 2 decimal places
            string nextText = currentText.Remove(selStart, selLength).Insert(selStart, e.KeyChar.ToString());
            int dotIndex = nextText.IndexOf('.');
            if (dotIndex >= 0 && nextText.Length - dotIndex - 1 > 2)
            {
                e.Handled = true;
            }
        }

        private void DecimalTextBox_TextChanged(object sender, EventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (tb == null) return;

            string current = tb.Text;
            string sanitized = SanitizeDecimalText(current);

            if (current != sanitized)
            {
                int cursor = Math.Max(0, tb.SelectionStart - (current.Length - sanitized.Length));
                tb.Text = sanitized;
                tb.SelectionStart = Math.Min(cursor, sanitized.Length);
            }

            ValidateSaveButtonState();
        }

        private void IntegerTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void IntegerTextBox_TextChanged(object sender, EventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (tb == null) return;

            string current = tb.Text;
            string sanitized = SanitizeIntegerText(current);

            if (current != sanitized)
            {
                int cursor = Math.Max(0, tb.SelectionStart - (current.Length - sanitized.Length));
                tb.Text = sanitized;
                tb.SelectionStart = Math.Min(cursor, sanitized.Length);
            }

            ValidateSaveButtonState();
        }

        private void ValidateSaveButtonState()
        {
            if (savebtn == null || editproductsgrid == null) return;

            foreach (DataGridViewRow row in editproductsgrid.Rows)
            {
                string rawCap = row.Cells["Capital"].Value?.ToString() ?? string.Empty;
                string rawPrc = row.Cells["Price"].Value?.ToString() ?? string.Empty;
                string rawStock = row.Cells["StockCorrection"].Value?.ToString() ?? string.Empty;

                // Read live text if the user is currently typing inside Capital, Price, or StockCorrection of this row
                if (editproductsgrid.IsCurrentCellInEditMode &&
                    editproductsgrid.CurrentRow != null &&
                    editproductsgrid.CurrentRow.Index == row.Index &&
                    editproductsgrid.EditingControl is TextBox editingTb)
                {
                    string activeCol = editproductsgrid.CurrentCell.OwningColumn.Name;
                    if (activeCol == "Capital") rawCap = editingTb.Text;
                    else if (activeCol == "Price") rawPrc = editingTb.Text;
                    else if (activeCol == "StockCorrection") rawStock = editingTb.Text;
                }

                if (!decimal.TryParse(rawCap.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal capVal) ||
                    !decimal.TryParse(rawPrc.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal prcVal) ||
                    capVal >= prcVal)
                {
                    savebtn.Enabled = false;
                    return;
                }

                if (!int.TryParse(rawStock.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out int stockVal) ||
                    stockVal < 0)
                {
                    savebtn.Enabled = false;
                    return;
                }
            }

            savebtn.Enabled = editproductsgrid.Rows.Count > 0;
        }

        private string SanitizeDecimalText(string input)
        {
            StringBuilder sb = new StringBuilder();
            bool hasDot = false;
            int decimalsCount = 0;

            foreach (char c in input)
            {
                if (char.IsDigit(c))
                {
                    if (hasDot)
                    {
                        if (decimalsCount >= 2) continue;
                        decimalsCount++;
                    }
                    sb.Append(c);
                }
                else if (c == '.' && !hasDot)
                {
                    hasDot = true;
                    sb.Append(c);
                }
            }

            return sb.ToString();
        }

        private string SanitizeIntegerText(string input)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in input)
            {
                if (char.IsDigit(c))
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        private string NormalizeDecimalString(string raw)
        {
            raw = (raw ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(raw))
                return string.Empty;

            if (raw == ".")
                raw = "0.00";
            else if (raw.StartsWith("."))
                raw = "0" + raw;
            else if (raw.EndsWith("."))
                raw += "00";

            if (decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal parsed) && parsed >= 0)
            {
                return parsed.ToString("0.00", CultureInfo.InvariantCulture);
            }

            return raw;
        }

        private string NormalizeIntegerString(string raw)
        {
            raw = (raw ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(raw))
                return string.Empty;

            if (int.TryParse(raw, NumberStyles.None, CultureInfo.InvariantCulture, out int parsed) && parsed >= 0)
            {
                return parsed.ToString(CultureInfo.InvariantCulture);
            }

            return raw;
        }

        private void ComboBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            ComboBox combo = sender as ComboBox;
            if (combo == null) return;

            bool isHovered = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            Color backColor = isHovered ? Color.FromArgb(12, 17, 44) : Color.White;
            Color foreColor = isHovered ? Color.White : Color.Black;

            using (SolidBrush bgBrush = new SolidBrush(backColor))
            {
                e.Graphics.FillRectangle(bgBrush, e.Bounds);
            }

            string text = combo.Items[e.Index].ToString();
            using (SolidBrush textBrush = new SolidBrush(foreColor))
            {
                StringFormat format = new StringFormat
                {
                    LineAlignment = StringAlignment.Center,
                    Alignment = StringAlignment.Near
                };

                e.Graphics.DrawString(text, combo.Font, textBrush, e.Bounds, format);
            }
        }

        private void EditProduct_Load(object sender, EventArgs e)
        {
            if (editproductsgrid.Rows.Count == 0)
            {
                MessageBox.Show("No editable products were selected.", "Edit Products", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        private void savebtn_Click(object sender, EventArgs e)
        {
            editproductsgrid.EndEdit();

            HashSet<string> batchNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            List<string> stockChanges = new List<string>();

            foreach (DataGridViewRow row in editproductsgrid.Rows)
            {
                int prodId = Convert.ToInt32(row.Cells["ProductID"].Value);
                string prodName = (row.Cells["ProductName"].Value?.ToString() ?? string.Empty).Trim();
                string cat = row.Cells["Category"].Value?.ToString() ?? string.Empty;
                string subCat = row.Cells["SubCategory"].Value?.ToString() ?? string.Empty;
                string rawCapital = NormalizeDecimalString(row.Cells["Capital"].Value?.ToString() ?? string.Empty);
                string rawPrice = NormalizeDecimalString(row.Cells["Price"].Value?.ToString() ?? string.Empty);
                string rawStock = NormalizeIntegerString(row.Cells["StockCorrection"].Value?.ToString() ?? string.Empty);

                row.Cells["ProductName"].Value = prodName;
                row.Cells["Capital"].Value = rawCapital;
                row.Cells["Price"].Value = rawPrice;
                row.Cells["StockCorrection"].Value = rawStock;

                if (string.IsNullOrWhiteSpace(prodName) ||
                    string.IsNullOrWhiteSpace(cat) ||
                    string.IsNullOrWhiteSpace(subCat) ||
                    string.IsNullOrWhiteSpace(rawCapital) ||
                    string.IsNullOrWhiteSpace(rawPrice) ||
                    string.IsNullOrWhiteSpace(rawStock))
                {
                    MessageBox.Show("Please complete all fields (Product Name, Category, Sub-Category, Capital, Price, and Stock Correction) for every row.", "Incomplete Details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.Equals(prodName, SystemServiceProductName, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show($"\"{SystemServiceProductName}\" is a reserved system item name.", "Reserved Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!Regex.IsMatch(rawCapital, @"^\d+(\.\d{1,2})?$") ||
                    !decimal.TryParse(rawCapital, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal capitalVal) ||
                    capitalVal < 0)
                {
                    MessageBox.Show($"Invalid Capital value for \"{prodName}\". Use numbers only with up to 2 decimal places.", "Invalid Capital", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!Regex.IsMatch(rawPrice, @"^\d+(\.\d{1,2})?$") ||
                    !decimal.TryParse(rawPrice, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal priceVal) ||
                    priceVal < 0)
                {
                    MessageBox.Show($"Invalid Price value for \"{prodName}\". Use numbers only with up to 2 decimal places.", "Invalid Price", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(rawStock, NumberStyles.None, CultureInfo.InvariantCulture, out int newStockVal) ||
                    newStockVal < 0)
                {
                    MessageBox.Show($"Invalid Stock Correction value for \"{prodName}\". Use whole numbers only (0 or greater).", "Invalid Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!batchNames.Add(prodName))
                {
                    MessageBox.Show($"Duplicate product name \"{prodName}\" found in the edit list.", "Duplicate Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    DataTable dupDt = DB.GetTable(
                        "SELECT COUNT(*) FROM Products WHERE LOWER(ProductName) = LOWER(@Name) AND ProductID != @ID",
                        new SqlParameter[]
                        {
                            new SqlParameter("@Name", prodName),
                            new SqlParameter("@ID", prodId)
                        }
                    );

                    if (dupDt.Rows.Count > 0 && Convert.ToInt32(dupDt.Rows[0][0]) > 0)
                    {
                        MessageBox.Show($"Another product named \"{prodName}\" already exists in inventory.", "Duplicate Product", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error validating product name: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (capitalVal >= priceVal)
                {
                    savebtn.Enabled = false;
                    MessageBox.Show(
                        $"Capital (PHP {capitalVal:N2}) for \"{prodName}\" must be lower than its Selling Price (PHP {priceVal:N2}).",
                        "Invalid Margin",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                int.TryParse(row.Cells["Stocks"].Value?.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int originalStockVal);
                if (newStockVal != originalStockVal)
                {
                    stockChanges.Add($"• {prodName}: {originalStockVal} → {newStockVal}");
                }
            }

            string confirmMessage = stockChanges.Count > 0
                ? "Please double-check all edits before saving.\n\nStock Corrections to apply:\n" +
                  string.Join("\n", stockChanges) +
                  "\n\nAre you sure you want to save these changes?"
                : "Are you sure you want to save these changes?";

            DialogResult dialogResult = MessageBox.Show(
                confirmMessage,
                "Confirm Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2
            );

            if (dialogResult == DialogResult.Yes)
            {
                List<string> queries = new List<string>();
                List<SqlParameter[]> allParameters = new List<SqlParameter[]>();

                foreach (DataGridViewRow row in editproductsgrid.Rows)
                {
                    int.TryParse(row.Cells["Stocks"].Value?.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int originalStockVal);
                    int newStockVal = int.Parse(row.Cells["StockCorrection"].Value.ToString(), NumberStyles.None, CultureInfo.InvariantCulture);

                    if (newStockVal != originalStockVal)
                    {
                        string query = @"UPDATE Products 
                                         SET ProductName = @Name, 
                                             Category = @Cat, 
                                             SubCategory = @SubCat, 
                                             Capital = @Capital,
                                             Price = @Price,
                                             Stocks = @Stocks
                                         WHERE ProductID = @ID AND ProductName <> @SystemItem";
                        queries.Add(query);

                        allParameters.Add(new SqlParameter[]
                        {
                            new SqlParameter("@Name", row.Cells["ProductName"].Value.ToString().Trim()),
                            new SqlParameter("@Cat", row.Cells["Category"].Value.ToString()),
                            new SqlParameter("@SubCat", row.Cells["SubCategory"].Value.ToString()),
                            new SqlParameter("@Capital", Convert.ToDecimal(row.Cells["Capital"].Value, CultureInfo.InvariantCulture)),
                            new SqlParameter("@Price", Convert.ToDecimal(row.Cells["Price"].Value, CultureInfo.InvariantCulture)),
                            new SqlParameter("@Stocks", newStockVal),
                            new SqlParameter("@ID", Convert.ToInt32(row.Cells["ProductID"].Value)),
                            new SqlParameter("@SystemItem", SystemServiceProductName)
                        });
                    }
                    else
                    {
                        string query = @"UPDATE Products 
                                         SET ProductName = @Name, 
                                             Category = @Cat, 
                                             SubCategory = @SubCat, 
                                             Capital = @Capital,
                                             Price = @Price 
                                         WHERE ProductID = @ID AND ProductName <> @SystemItem";
                        queries.Add(query);

                        allParameters.Add(new SqlParameter[]
                        {
                            new SqlParameter("@Name", row.Cells["ProductName"].Value.ToString().Trim()),
                            new SqlParameter("@Cat", row.Cells["Category"].Value.ToString()),
                            new SqlParameter("@SubCat", row.Cells["SubCategory"].Value.ToString()),
                            new SqlParameter("@Capital", Convert.ToDecimal(row.Cells["Capital"].Value, CultureInfo.InvariantCulture)),
                            new SqlParameter("@Price", Convert.ToDecimal(row.Cells["Price"].Value, CultureInfo.InvariantCulture)),
                            new SqlParameter("@ID", Convert.ToInt32(row.Cells["ProductID"].Value)),
                            new SqlParameter("@SystemItem", SystemServiceProductName)
                        });
                    }
                }

                bool success = DB.ExecuteTransaction(queries.ToArray(), allParameters.ToArray());

                if (success)
                {
                    MessageBox.Show("Products updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("An error occurred while updating the products. No changes were saved.", "Transaction Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void cancelbtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}