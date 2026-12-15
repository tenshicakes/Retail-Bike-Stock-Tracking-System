using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using ReaLTaiizor.Controls;

namespace Capstone_Montalan
{
    public partial class AddProducts : Form
    {
        public AddProducts()
        {
            InitializeComponent();

            // Attach strict input guards to the inner TextBox of each DungeonTextBox
            ConfigureNumericInput(capital, allowDecimal: true);
            ConfigureNumericInput(price, allowDecimal: true);
            ConfigureNumericInput(stocks, allowDecimal: false);

            capital.Leave += capital_Leave;
            price.Leave += price_Leave;

            if (categorydrop.Items.Count == 0)
            {
                categorydrop.Items.AddRange(new object[]
                {
                    "Whole Bikes",
                    "Bike Parts",
                    "Accessories"
                });
            }

            if (categorydrop.Items.Count > 0)
            {
                categorydrop.SelectedIndex = 0;
                LoadSubCategories();
            }
        }

        private void ConfigureNumericInput(DungeonTextBox dungeonBox, bool allowDecimal)
        {
            if (dungeonBox == null) return;

            TextBox innerTb = dungeonBox.Controls.OfType<TextBox>().FirstOrDefault();

            if (innerTb != null)
            {
                innerTb.ShortcutsEnabled = true;
                innerTb.KeyPress += (s, e) =>
                {
                    if (char.IsControl(e.KeyChar))
                        return;

                    if (allowDecimal && e.KeyChar == '.')
                    {
                        string remaining = innerTb.Text.Remove(innerTb.SelectionStart, innerTb.SelectionLength);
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

                    if (allowDecimal)
                    {
                        string nextText = innerTb.Text.Remove(innerTb.SelectionStart, innerTb.SelectionLength).Insert(innerTb.SelectionStart, e.KeyChar.ToString());
                        int dotIndex = nextText.IndexOf('.');
                        if (dotIndex != -1 && nextText.Length - dotIndex - 1 > 2)
                        {
                            e.Handled = true;
                        }
                    }
                };
            }

            dungeonBox.TextChanged += (s, e) =>
            {
                string current = dungeonBox.Text;
                string sanitized = allowDecimal ? SanitizePriceText(current) : SanitizeIntegerText(current);

                if (current != sanitized)
                {
                    int cursor = innerTb != null ? Math.Max(0, innerTb.SelectionStart - (current.Length - sanitized.Length)) : sanitized.Length;
                    dungeonBox.Text = sanitized;
                    if (innerTb != null)
                    {
                        innerTb.SelectionStart = Math.Min(cursor, sanitized.Length);
                    }
                }

                if (allowDecimal)
                {
                    ValidateCapitalAndPrice();
                }
            };
        }

        private void ValidateCapitalAndPrice()
        {
            string rawCap = (capital?.Text ?? string.Empty).Trim();
            string rawPrc = (price?.Text ?? string.Empty).Trim();

            if (decimal.TryParse(rawCap, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal capVal) &&
                decimal.TryParse(rawPrc, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal prcVal))
            {
                addbtn.Enabled = capVal < prcVal;
            }
            else
            {
                // Keep enabled while either field is still empty so FilloutAllField prompt works if clicked
                addbtn.Enabled = true;
            }
        }

        private string SanitizeIntegerText(string input)
        {
            return new string(input.Where(char.IsDigit).ToArray());
        }

        private string SanitizePriceText(string input)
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

        private void categorydrop_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSubCategories();
        }

        private void LoadSubCategories()
        {
            if (categorydrop.SelectedItem == null) return;

            subcategorydrop.Items.Clear();

            switch (categorydrop.SelectedItem.ToString())
            {
                case "Whole Bikes":
                    subcategorydrop.Items.Add("Mountain Bikes");
                    subcategorydrop.Items.Add("Road Bikes");
                    subcategorydrop.Items.Add("Fixie Bikes");
                    subcategorydrop.Items.Add("Gravel Bikes");
                    subcategorydrop.Items.Add("Kids Bikes");
                    subcategorydrop.Items.Add("Folding Bikes");
                    subcategorydrop.Items.Add("BMX Bikes");
                    subcategorydrop.Items.Add("Electric Bikes");
                    subcategorydrop.Items.Add("Fat Bikes");
                    break;

                case "Bike Parts":
                    subcategorydrop.Items.Add("Framesets");
                    subcategorydrop.Items.Add("Cockpit");
                    subcategorydrop.Items.Add("Wheelsets");
                    subcategorydrop.Items.Add("Drivetrain");
                    subcategorydrop.Items.Add("Braking System");
                    subcategorydrop.Items.Add("Miscellaneous");
                    break;

                case "Accessories":
                    subcategorydrop.Items.Add("Safety Gear");
                    subcategorydrop.Items.Add("Bike Attachments");
                    subcategorydrop.Items.Add("Security");
                    subcategorydrop.Items.Add("Storage");
                    subcategorydrop.Items.Add("Maintenance");
                    subcategorydrop.Items.Add("Miscellaneous");
                    break;
            }

            if (subcategorydrop.Items.Count > 0)
            {
                subcategorydrop.SelectedIndex = 0;
            }
        }

        private void capital_Leave(object sender, EventArgs e)
        {
            NormalizeDecimalBox(capital);
            ValidateCapitalAndPrice();
        }

        private void price_Leave(object sender, EventArgs e)
        {
            NormalizeDecimalBox(price);
            ValidateCapitalAndPrice();
        }

        private void NormalizeDecimalBox(DungeonTextBox targetBox)
        {
            if (targetBox == null) return;

            string raw = targetBox.Text.Trim();
            if (string.IsNullOrEmpty(raw))
                return;

            if (raw == ".")
                raw = "0.00";
            else if (raw.StartsWith("."))
                raw = "0" + raw;
            else if (raw.EndsWith("."))
                raw += "00";

            if (decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal parsed) && parsed >= 0)
            {
                targetBox.Text = parsed.ToString("0.00", CultureInfo.InvariantCulture);
            }
        }

        private void price_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            if (e.KeyChar == '.')
            {
                if (price.Text.Contains("."))
                    e.Handled = true;
                return;
            }

            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                return;
            }

            int dotIndex = price.Text.IndexOf('.');
            if (dotIndex != -1 && price.Text.Length - dotIndex > 2)
            {
                e.Handled = true;
            }
        }

        private void stocks_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void addbtn_Click(object sender, EventArgs e)
        {
            string prodName = productname.Text.Trim();
            NormalizeDecimalBox(capital);
            NormalizeDecimalBox(price);

            string rawCapital = capital.Text.Trim();
            string rawPrice = price.Text.Trim();
            string rawStocks = stocks.Text.Trim();
            string category = categorydrop.SelectedItem?.ToString();
            string subCategory = subcategorydrop.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(prodName) ||
                string.IsNullOrWhiteSpace(rawCapital) ||
                string.IsNullOrWhiteSpace(rawPrice) ||
                string.IsNullOrWhiteSpace(rawStocks) ||
                string.IsNullOrWhiteSpace(category) ||
                string.IsNullOrWhiteSpace(subCategory))
            {
                FilloutAllField allfield = new FilloutAllField();
                allfield.ShowDialog();
                return;
            }

            if (!Regex.IsMatch(rawCapital, @"^\d+(\.\d{1,2})?$") ||
                !decimal.TryParse(rawCapital, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal productCapital) ||
                productCapital < 0)
            {
                MessageBox.Show("Please enter a valid capital cost (numbers only, with up to two decimal places).", "Invalid Capital", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                capital.Focus();
                return;
            }

            if (!Regex.IsMatch(rawPrice, @"^\d+(\.\d{1,2})?$") ||
                !decimal.TryParse(rawPrice, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal productPrice) ||
                productPrice < 0)
            {
                MessageBox.Show("Please enter a valid price (numbers only, with up to two decimal places).", "Invalid Price", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                price.Focus();
                return;
            }

            capital.Text = productCapital.ToString("0.00", CultureInfo.InvariantCulture);
            price.Text = productPrice.ToString("0.00", CultureInfo.InvariantCulture);

            if (!rawStocks.All(char.IsDigit) || !int.TryParse(rawStocks, out int initialStocks) || initialStocks < 0)
            {
                MessageBox.Show("Initial stocks must be a valid whole number.", "Invalid Stock Quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                stocks.Focus();
                return;
            }

            if (productCapital >= productPrice)
            {
                addbtn.Enabled = false;
                MessageBox.Show(
                    $"Capital (PHP {productCapital:N2}) must be lower than the Selling Price (PHP {productPrice:N2}).",
                    "Invalid Margin",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                price.Focus();
                return;
            }

            try
            {
                string checkQuery = "SELECT COUNT(*) FROM Products WHERE LOWER(ProductName) = LOWER(@ProductName)";
                SqlParameter[] checkParams = new SqlParameter[]
                {
                    new SqlParameter("@ProductName", prodName)
                };

                DataTable checkDt = DB.GetTable(checkQuery, checkParams);
                if (checkDt.Rows.Count > 0 && Convert.ToInt32(checkDt.Rows[0][0]) > 0)
                {
                    MessageBox.Show("A product with this exact name already exists.", "Duplicate Product", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    productname.Focus();
                    return;
                }

                string insertProductQuery = @"
                    INSERT INTO Products (ProductName, Category, SubCategory, Capital, Price, Stocks, IsActive)
                    VALUES (@ProductName, @Category, @SubCategory, @Capital, @Price, @Stocks, 1)";

                SqlParameter[] insertProductParams = new SqlParameter[]
                {
                    new SqlParameter("@ProductName", prodName),
                    new SqlParameter("@Category", category),
                    new SqlParameter("@SubCategory", subCategory),
                    new SqlParameter("@Capital", productCapital),
                    new SqlParameter("@Price", productPrice),
                    new SqlParameter("@Stocks", initialStocks)
                };

                string[] queries = new string[] { insertProductQuery };
                SqlParameter[][] parameterList = new SqlParameter[][] { insertProductParams };

                bool success = DB.ExecuteTransaction(queries, parameterList);

                if (success)
                {
                    ProductAdded prodadd = new ProductAdded();
                    prodadd.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to add product. The transaction was rolled back.", "Transaction Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding product: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddProducts_Load(object sender, EventArgs e)
        {

        }

        private void cancelbtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}