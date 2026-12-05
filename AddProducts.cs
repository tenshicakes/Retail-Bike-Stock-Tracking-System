using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
            ConfigureNumericInput(price, allowDecimal: true);
            ConfigureNumericInput(stocks, allowDecimal: false);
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
                        if (innerTb.Text.Contains("."))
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

                    // Limit to 2 digits after the decimal point (unless replacing selected text)
                    if (allowDecimal && innerTb.SelectionLength == 0)
                    {
                        int dotIndex = innerTb.Text.IndexOf('.');
                        if (dotIndex != -1 && innerTb.SelectionStart > dotIndex && innerTb.Text.Length - dotIndex > 2)
                        {
                            e.Handled = true;
                        }
                    }
                };
            }

            // Fallback sanitizer for pasted text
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
            };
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

        private void price_KeyPress(object sender, KeyPressEventArgs e)
        {
           
            if (char.IsControl(e.KeyChar))
                return;

            if (e.KeyChar == '.')
            {
                if (price.Text.Contains("."))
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

            
            int dotIndex = price.Text.IndexOf('.');
            if (dotIndex != -1 && price.Text.Length - dotIndex > 2)
            {
                e.Handled = true;
            }
        }

        private void price_Leave(object sender, EventArgs e)
        {
            NormalizePriceText();
        }

        private void NormalizePriceText()
        {
            string raw = price.Text.Trim();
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
                price.Text = parsed.ToString("0.00", CultureInfo.InvariantCulture);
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
            string rawPrice = price.Text.Trim();
            string rawStocks = stocks.Text.Trim();
            string category = categorydrop.SelectedItem?.ToString();
            string subCategory = subcategorydrop.SelectedItem?.ToString();

           
            if (string.IsNullOrWhiteSpace(prodName) ||
                string.IsNullOrWhiteSpace(rawPrice) ||
                string.IsNullOrWhiteSpace(rawStocks) ||
                string.IsNullOrWhiteSpace(category) ||
                string.IsNullOrWhiteSpace(subCategory))
            {
                MessageBox.Show("Please fill out all fields before adding the product.", "Missing Fields", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           
            if (rawPrice.EndsWith(".") && rawPrice != ".")
            {
                rawPrice += "00";
            }

            if (!Regex.IsMatch(rawPrice, @"^\d+(\.\d{1,2})?$") ||
                !decimal.TryParse(rawPrice, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal productPrice))
            {
                MessageBox.Show("Please enter a valid price (numbers only, with up to two decimal places).", "Invalid Price", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                price.Focus();
                return;
            }

           
            price.Text = productPrice.ToString("0.00", CultureInfo.InvariantCulture);

            
            if (!rawStocks.All(char.IsDigit) || !int.TryParse(rawStocks, out int initialStocks))
            {
                MessageBox.Show("Initial stocks must be a valid whole number.", "Invalid Stock Quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                stocks.Focus();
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
                    INSERT INTO Products (ProductName, Category, SubCategory, Price, Stocks)
                    VALUES (@ProductName, @Category, @SubCategory, @Price, @Stocks)";

                SqlParameter[] insertProductParams = new SqlParameter[]
                {
                    new SqlParameter("@ProductName", prodName),
                    new SqlParameter("@Category", category),
                    new SqlParameter("@SubCategory", subCategory),
                    new SqlParameter("@Price", productPrice),
                    new SqlParameter("@Stocks", initialStocks)
                };

                string[] queries = new string[] { insertProductQuery };
                SqlParameter[][] parameterList = new SqlParameter[][] { insertProductParams };

                bool success = DB.ExecuteTransaction(queries, parameterList);

                if (success)
                {
                    MessageBox.Show("Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
