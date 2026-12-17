using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using iText.IO.Font.Constants;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;
using ReaLTaiizor.Controls;
using Color = System.Drawing.Color;
using IOPath = System.IO.Path;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using WinPanel = System.Windows.Forms.Panel;
using WinButton = System.Windows.Forms.Button;

namespace Capstone_Montalan
{
    
    public partial class Dashboard : Form
    {
        public string currentUserRole = "";
        bool isFiltering = false;
        private Calculator calcForm = null;
        public Dashboard(string role)
        {
            InitializeComponent();
            currentUserRole = role;
            this.DoubleBuffered = true;
           

        }

       

        private void Dashboard_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit(); 
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            SetActiveButton(homebtn);
            ShowPanel(homecont);

            timer1.Interval = 1000;
            timer1.Start();

            timetext.Refresh();
            datetext.Refresh();

            RefreshAllGridsAfterFormClose();
            RBACFunctionality();
            LoadProductsToGrid();
            SetupGridStyle();

            admintext.Text = GlobalVariables.storedusername;

            InitializeLogsSection();




        }

        private void RefreshAllGridsAfterFormClose()
        {
            
            UpdateDashboardStats();
            LoadProductsToGrid();
            LoadProductsToLogsGrid();
            LoadProductsToLowStockGrid();
            LoadProductsToNoStockGrid();
            LoadProductsToSearchGrid();
            LoadAccsToAllAccsGrid();
            SetupGridStyle();
            SetupLogsGridStyle();
            SetupLowStockGridStyle();
            SetupNoStockGridStyle();
            SetupSearchGridStyle();
            SetupAllAccsGridStyle();
            homecont.Refresh();
            searchcont.Refresh();
            lowstockscont.Refresh();
            nostockscont.Refresh();
            logscont.Refresh();
            accountscont.Refresh();
 
        }



        //---------------------------------------------------- ACTIVE BUTTONS FOR SIDEBAR ------------------------------------------------------ 

        private WinButton activeButton = null;

        

        private void SetActiveButton(WinButton clickedBtn)
        {

            WinButton[] sidebarButtons = { homebtn, searchbtn, lowbtn, nobtn, logsbtn, accountsbtn };

            foreach (WinButton btn in sidebarButtons)
            {
                btn.BackColor = Color.White;
                btn.ForeColor = Color.Black;
            }

            clickedBtn.BackColor = Color.FromArgb(151, 185, 241);
            clickedBtn.ForeColor = Color.Black;

            activeButton = clickedBtn;
        }

        private void ShowPanel(WinPanel panelToShow)
        {
            WinPanel[] panels = { homecont, searchcont, lowcont, nocont, logscont, accountscont };

            foreach (WinPanel pnl in panels)
            {
                pnl.Visible = false;
            }

            panelToShow.Visible = true;
        }

        


        bool sidebarExpand = true;
        private void sidebarTransition_Tick(object sender, EventArgs e)
        {

            float minWidth = 77f;
            float maxWidth = 305f;

            tableLayoutPanel1.SuspendLayout();

            if (sidebarExpand)
            {
                tableLayoutPanel1.ColumnStyles[0].Width -=305f;
                if (tableLayoutPanel1.ColumnStyles[0].Width <= minWidth)
                {
                    tableLayoutPanel1.ColumnStyles[0].Width = minWidth;
                    sidebarExpand = false;
                    sidebarTransition.Stop();
                }
            }
            else
            {
                tableLayoutPanel1.ColumnStyles[0].Width += 305f;
                if (tableLayoutPanel1.ColumnStyles[0].Width >= maxWidth)
                {
                    tableLayoutPanel1.ColumnStyles[0].Width = maxWidth;
                    sidebarExpand = true;
                    sidebarTransition.Stop();
                }
            }
            tableLayoutPanel1.ResumeLayout();


        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            sidebarTransition.Start();
        }

        //==========================
        //RBAC FUNCTIONALITY
        //==========================

        private void RBACFunctionality()
        {
            string role = currentUserRole?.Trim().ToLower() ?? "";
            if (role == "admin")
            {
                return;
            }
            if (role == "owner")
            {
                
                accountsbtn.Visible = false;
                accountscont.Visible = false;
            }
            else if (role == "staff")
            {
                managementtitle.Visible = false;
                addproductsbtn.Visible = false;
                accountsbtn.Visible = false;
                accountscont.Visible = false;

                //lowcont.Visible = false;
                //nocont.Visible = false;

                //lowbtn.Visible = false;
                //nobtn.Visible = false;

                editproductbtn.Visible = false;
                deactproduct.Visible = false;
            }

            else if (role == "mechanic")
            {
                managementtitle.Visible = false;
                homestockin.Visible = false;
                lowstockin.Visible = false;
                nostockin.Visible = false;
                searchstockin.Visible = false;
                addproductsbtn.Visible = false;
                accountsbtn.Visible = false;
                accountscont.Visible = false;

                //lowcont.Visible = false;
                //nocont.Visible = false;

                //lowbtn.Visible = false;
                //nobtn.Visible = false;

                //logsbtn.Visible = false;
                //logscont.Visible = false;

                editproductbtn.Visible = false;
                deactproduct.Visible = false;

                

            }
        }


        private void calculatorbtn_Click(object sender, EventArgs e)

        {
            if (calcForm == null || calcForm.IsDisposed)
            {
                calcForm = new Calculator();
                calcForm.Show();
            }
            else
            {
                
                if (calcForm.WindowState == FormWindowState.Minimized)
                {
                    calcForm.WindowState = FormWindowState.Normal; 
                }

                calcForm.BringToFront();
                calcForm.Focus();
            }
        }
            

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            calculator.BackColor = Color.Gray;
        }

        private void calculator_MouseUp(object sender, MouseEventArgs e)
        {
            calculator.BackColor = Color.White;
        }

        private bool IsProductActive(DataGridViewRow row)
        {
            DataGridView grid = row.DataGridView;

            if (grid != null && grid.Columns.Contains("Status"))
            {
                string status = row.Cells["Status"].Value?.ToString();
                return string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase);
            }

            if (grid != null && grid.Columns.Contains("IsActive"))
            {
                object val = row.Cells["IsActive"].Value;
                if (val == null || val == DBNull.Value) return false;

                string strVal = val.ToString();
                if (string.Equals(strVal, "Active", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(strVal, "Activated", StringComparison.OrdinalIgnoreCase))
                    return true;
                if (string.Equals(strVal, "Deactivated", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(strVal, "Inactive", StringComparison.OrdinalIgnoreCase))
                    return false;

                return Convert.ToBoolean(val);
            }

            
            int productId = Convert.ToInt32(row.Cells["ProductID"].Value);
            string query = "SELECT IsActive FROM Products WHERE ProductID = @ProductID";
            DataTable dt = DB.GetTable(query, new SqlParameter[] { new SqlParameter("@ProductID", productId) });

            return dt.Rows.Count > 0 && Convert.ToBoolean(dt.Rows[0]["IsActive"]);
        }

        //==========================
        //PROFILE DETAILS FUNCTION
        //==========================
        private void profiledetails_Click(object sender, EventArgs e)
        {
            using (ProfileDetails profileForm = new ProfileDetails())
            {
                profileForm.ShowDialog();
                
            }
            admintext.Text = GlobalVariables.storedusername;
        }

        //---------------------------------------------------- HOME SECTION -----------------------------------------------------------

        //========================
        //HOME BUTTON
        //========================
        private void homebtn_Click(object sender, EventArgs e)
        {
            SetActiveButton(homebtn);
            ShowPanel(homecont);
            UpdateDashboardStats();
            LoadProductsToGrid();
        }




        //========================
        //PRODUCTS GRID DESIGN
        //========================
        private void SetupGridStyle()
        {
 
            ProductsGrid.BackgroundColor = Color.White;
            ProductsGrid.BorderStyle = BorderStyle.None;
            ProductsGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            ProductsGrid.RowHeadersVisible = false;
            ProductsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ProductsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ProductsGrid.MultiSelect = true;
            ProductsGrid.ReadOnly = true;
            ProductsGrid.AllowUserToAddRows = false;

            ProductsGrid.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            ProductsGrid.DefaultCellStyle.BackColor = Color.White;
            ProductsGrid.DefaultCellStyle.ForeColor = Color.Black;
            ProductsGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(12, 17, 44);
            ProductsGrid.DefaultCellStyle.SelectionForeColor = Color.White;

            ProductsGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            ProductsGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            ProductsGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            ProductsGrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            ProductsGrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.Black;

            ProductsGrid.EnableHeadersVisualStyles = false;
            ProductsGrid.RowTemplate.Height = 40;
        }

        //=======================
        // ADD/REMOVE PRODUCTS BUTTON
        //=======================

        private void addproductsbtn_Click(object sender, EventArgs e)
        {
            AddProducts addprod = new AddProducts();
            addprod.ShowDialog();
            RefreshAllGridsAfterFormClose();
        }


        //========================
        //HOME STOCK-IN AND STOCK-OUT BUTTONS
        //========================
        private void homestockin_Click(object sender, EventArgs e) => OpenLogInfoForm("Stock-in");
        private void homestockout_Click_1(object sender, EventArgs e) => OpenLogInfoForm("Stock-out");



        //========================
        //HOME OPEN LOG INFO FORM FUNCTION
        //========================
        private void OpenLogInfoForm(string action)
        {
            if (ProductsGrid.SelectedRows.Count == 0)
            {
                ProductNoSelect productnoselect = new ProductNoSelect("Please select at least one product.");
                productnoselect.ShowDialog();
                return;
            }

            List<DataGridViewRow> activeRows = new List<DataGridViewRow>();
            foreach (DataGridViewRow row in ProductsGrid.SelectedRows)
            {
                if (IsProductActive(row))
                {
                    activeRows.Add(row);
                }
            }

            if (activeRows.Count == 0)
            {
                DeactivatedProductsPrompt deacprod = new DeactivatedProductsPrompt();
                deacprod.ShowDialog();
                return;
            }

            if (action == "Stock-out")
            {
                foreach (DataGridViewRow row in activeRows)
                {
                    int currentStock = Convert.ToInt32(row.Cells["Stocks"].Value);
                    if (currentStock <= 0)
                    {
                        StockoutZeroStock stockoutzerostock = new StockoutZeroStock("Cannot stockout selected product(s) because it has 0 stocks.");
                        stockoutzerostock.ShowDialog();
                        return;
                    }
                }
            }

            DataTable selectedItems = new DataTable();
            selectedItems.Columns.Add("ProductID");
            selectedItems.Columns.Add("ProductName");
            selectedItems.Columns.Add("Stocks");
            selectedItems.Columns.Add("Capital");
            selectedItems.Columns.Add("Price");

            foreach (DataGridViewRow row in activeRows)
            {
                selectedItems.Rows.Add(
                    row.Cells["ProductID"].Value,
                    row.Cells["ProductName"].Value,
                    row.Cells["Stocks"].Value,
                    row.Cells["Capital"].Value,
                    row.Cells["Price"].Value
                );
            }

            LaunchOrAppendLogInfoForm(selectedItems, action);
        }

        private LogInfoForm _activeLogForm = null;

        private void LaunchOrAppendLogInfoForm(DataTable selectedItems, string action)
        {
            if (_activeLogForm != null && !_activeLogForm.IsDisposed)
            {
                if (!string.Equals(_activeLogForm.CurrentAction, action, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(
                        $"A {_activeLogForm.CurrentAction} window is already open. Please submit or cancel it before starting a {action} transaction.",
                        "Active Transaction in Progress",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    if (_activeLogForm.WindowState == FormWindowState.Minimized)
                        _activeLogForm.WindowState = FormWindowState.Normal;

                    _activeLogForm.BringToFront();
                    _activeLogForm.Activate();
                    return;
                }

                _activeLogForm.AddItems(selectedItems);

                if (_activeLogForm.WindowState == FormWindowState.Minimized)
                    _activeLogForm.WindowState = FormWindowState.Normal;

                _activeLogForm.BringToFront();
                _activeLogForm.Activate();
                return;
            }

            _activeLogForm = new LogInfoForm(selectedItems, action);
            _activeLogForm.FormClosed += (s, args) =>
            {
                _activeLogForm = null;
                RefreshAllGridsAfterFormClose();
            };
            _activeLogForm.Show(this);
        }


        //========================
        //DISPLAY PRODUCTS TO PRODUCTS GRID
        //========================
        private void LoadProductsToGrid()
        {
            bool isAdmin = string.Equals(currentUserRole, "Admin", StringComparison.OrdinalIgnoreCase) ||
                           string.Equals(currentUserRole, "Owner", StringComparison.OrdinalIgnoreCase);

            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\InventoryDB.mdf;Integrated Security=True";
            string query = @"SELECT ProductID, ProductName, Category, SubCategory, Capital, Price, Stocks, 
             CASE WHEN IsActive = 1 THEN 'Active' ELSE 'Deactivated' END AS Status 
             FROM Products
             WHERE ProductName <> 'Repair Service (No Parts)'";

            if (!isAdmin)
            {
                query += " AND IsActive = 1";
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    ProductsGrid.DataSource = dt;

                    ProductsGrid.Columns["ProductID"].HeaderText = "ID";
                    ProductsGrid.Columns["ProductID"].Width = 40;
                    ProductsGrid.Columns["ProductName"].HeaderText = "Product Name";
                    ProductsGrid.Columns["Category"].HeaderText = "Category";
                    ProductsGrid.Columns["SubCategory"].HeaderText = "Sub-Category";
                    ProductsGrid.Columns["Capital"].HeaderText = "Capital (PHP)";
                    ProductsGrid.Columns["Capital"].DefaultCellStyle.Format = "N2";
                    ProductsGrid.Columns["Capital"].Visible = isAdmin;
                    ProductsGrid.Columns["Price"].HeaderText = "Price (PHP)";
                    ProductsGrid.Columns["Price"].DefaultCellStyle.Format = "N2";
                    ProductsGrid.Columns["Stocks"].HeaderText = "Stock Level";
                    ProductsGrid.Columns["Status"].HeaderText = "Status";
                    ProductsGrid.Columns["Status"].Visible = isAdmin;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading inventory: " + ex.Message);
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timetext.Text = DateTime.Now.ToString("hh:mm:ss tt");
            datetext.Text = DateTime.Now.ToString("MM/dd/yyyy");
            timetext.Refresh();
            datetext.Refresh();
        }

        //========================
        //UPDATE DASHBOARD STATS FUNCTION
        //========================
        private readonly Dictionary<string, string> _defaultHomeAnalyticsTitles = new Dictionary<string, string>();

        private void UpdateDashboardStats()
        {
            // Cache original Designer texts for FoxBigLabel8 through FoxBigLabel14 once
            for (int i = 8; i <= 14; i++)
            {
                string labelName = $"FoxBigLabel{i}";
                Control lbl = this.Controls.Find(labelName, true).FirstOrDefault();
                if (lbl != null && !_defaultHomeAnalyticsTitles.ContainsKey(labelName))
                {
                    _defaultHomeAnalyticsTitles[labelName] = lbl.Text;
                }
            }

            bool isRestrictedRole = string.Equals(currentUserRole, "Staff", StringComparison.OrdinalIgnoreCase) ||
                                    string.Equals(currentUserRole, "Mechanic", StringComparison.OrdinalIgnoreCase);

            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\InventoryDB.mdf;Integrated Security=True";

            string query = @"
        -- 1. Inventory Counts & Current Inventory Capital
        SELECT 
            COUNT(*) AS TotalItems,
            ISNULL(SUM(CASE WHEN Stocks > 0 AND Stocks < 3 THEN 1 ELSE 0 END), 0) AS LowStock,
            ISNULL(SUM(CASE WHEN Stocks = 0 THEN 1 ELSE 0 END), 0) AS NoStock,
            ISNULL(SUM(Capital * Stocks), 0.00) AS InventoryCapital
        FROM Products
        WHERE IsActive = 1;

        -- 2. All-Time POS Financial Totals
        SELECT
            ISNULL(SUM(CASE WHEN TransactionType IN ('Retail Checkout', 'Repair') THEN TotalPrice + LaborFee ELSE 0.00 END), 0.00)
            - ISNULL(SUM(CASE WHEN TransactionType = 'Return' THEN TotalPrice ELSE 0.00 END), 0.00) AS GrossRevenue,

            ISNULL(SUM(CASE WHEN TransactionType = 'Repair' THEN LaborFee ELSE 0.00 END), 0.00) AS LaborRevenue,

            ISNULL(SUM(CASE WHEN TransactionType IN ('Retail Checkout', 'Repair') THEN Capital * Quantity ELSE 0.00 END), 0.00)
            - ISNULL(SUM(CASE WHEN TransactionType = 'Return' THEN Capital * Quantity ELSE 0.00 END), 0.00) AS ProductCOGS,

            ISNULL(SUM(CASE WHEN TransactionType = 'Damaged / Lost' THEN Capital * Quantity ELSE 0.00 END), 0.00) AS OperationalLosses
        FROM Logs;

        -- 3. Most Sold Item (Active Products with > 0 Net Units Sold)
        SELECT TOP 1
            p.ProductName,
            ISNULL(SUM(CASE 
                WHEN l.TransactionType IN ('Retail Checkout', 'Repair') THEN l.Quantity
                WHEN l.TransactionType = 'Return' THEN -l.Quantity
                ELSE 0 
            END), 0) AS NetSold
        FROM Products p
        INNER JOIN Logs l ON p.ProductID = l.ProductID
        WHERE p.IsActive = 1
        GROUP BY p.ProductID, p.ProductName
        HAVING ISNULL(SUM(CASE 
                WHEN l.TransactionType IN ('Retail Checkout', 'Repair') THEN l.Quantity
                WHEN l.TransactionType = 'Return' THEN -l.Quantity
                ELSE 0 
            END), 0) > 0
        ORDER BY NetSold DESC, p.ProductName ASC;

        -- 4. Least Sold Item (Active Products Ranked Lowest)
        SELECT TOP 1
            p.ProductName,
            CASE WHEN ISNULL(SUM(CASE 
                WHEN l.TransactionType IN ('Retail Checkout', 'Repair') THEN l.Quantity
                WHEN l.TransactionType = 'Return' THEN -l.Quantity
                ELSE 0 
            END), 0) < 0 THEN 0
            ELSE ISNULL(SUM(CASE 
                WHEN l.TransactionType IN ('Retail Checkout', 'Repair') THEN l.Quantity
                WHEN l.TransactionType = 'Return' THEN -l.Quantity
                ELSE 0 
            END), 0) END AS NetSold
        FROM Products p
        LEFT JOIN Logs l ON p.ProductID = l.ProductID
        WHERE p.IsActive = 1
        GROUP BY p.ProductID, p.ProductName
        ORDER BY NetSold ASC, p.ProductName ASC;";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        decimal inventoryCapital = 0m;
                        decimal grossRevenue = 0m;
                        decimal laborRevenue = 0m;
                        decimal productCOGS = 0m;
                        decimal operationalLosses = 0m;

                        // Result Set 1: Inventory Counts & Inventory Capital
                        if (reader.Read())
                        {
                            productlistnum.Text = reader["TotalItems"].ToString();
                            lowstocksnum.Text = reader["LowStock"].ToString();
                            nostocksnum.Text = reader["NoStock"].ToString();
                            inventoryCapital = Convert.ToDecimal(reader["InventoryCapital"]);
                        }

                        if (isRestrictedRole)
                        {
                            // Mask all POS analytics value labels for Staff & Mechanic
                            invcapitalnum.Text = "--";
                            grossrevnum.Text = "--";
                            laborrevnum.Text = "--";
                            oplossesnum.Text = "--";
                            grossprofitnum.Text = "--";
                            mostsoldlbl.Text = "--";
                            leastsoldlbl.Text = "--";

                            // Mask FoxBigLabel8 through FoxBigLabel14
                            for (int i = 8; i <= 14; i++)
                            {
                                Control lbl = this.Controls.Find($"FoxBigLabel{i}", true).FirstOrDefault();
                                if (lbl != null)
                                {
                                    lbl.Text = "--";
                                    lbl.Refresh();
                                }
                            }
                        }
                        else
                        {
                            // Restore original titles for FoxBigLabel8 through FoxBigLabel14
                            for (int i = 8; i <= 14; i++)
                            {
                                string labelName = $"FoxBigLabel{i}";
                                Control lbl = this.Controls.Find(labelName, true).FirstOrDefault();
                                if (lbl != null && _defaultHomeAnalyticsTitles.TryGetValue(labelName, out string originalText))
                                {
                                    lbl.Text = originalText;
                                    lbl.Refresh();
                                }
                            }

                            // Result Set 2: POS Financial Metrics
                            if (reader.NextResult() && reader.Read())
                            {
                                grossRevenue = Convert.ToDecimal(reader["GrossRevenue"]);
                                laborRevenue = Convert.ToDecimal(reader["LaborRevenue"]);
                                productCOGS = Convert.ToDecimal(reader["ProductCOGS"]);
                                operationalLosses = Convert.ToDecimal(reader["OperationalLosses"]);
                            }

                            decimal grossProfit = grossRevenue - productCOGS - operationalLosses;

                            invcapitalnum.Text = "₱" + inventoryCapital.ToString("N2");
                            grossrevnum.Text = "₱" + grossRevenue.ToString("N2");
                            laborrevnum.Text = "₱" + laborRevenue.ToString("N2");
                            oplossesnum.Text = "₱" + operationalLosses.ToString("N2");
                            grossprofitnum.Text = (grossProfit < 0 ? "-₱" + Math.Abs(grossProfit).ToString("N2") : "₱" + grossProfit.ToString("N2"));

                            // Result Set 3: Most Sold Item
                            if (reader.NextResult() && reader.Read())
                            {
                                string topName = reader["ProductName"].ToString();
                                int topQty = Convert.ToInt32(reader["NetSold"]);
                                mostsoldlbl.Text = $"{topName} ({topQty} sold)";
                            }
                            else
                            {
                                mostsoldlbl.Text = "None yet";
                            }

                            // Result Set 4: Least Sold Item
                            if (reader.NextResult() && reader.Read())
                            {
                                string leastName = reader["ProductName"].ToString();
                                int leastQty = Convert.ToInt32(reader["NetSold"]);
                                leastsoldlbl.Text = $"{leastName} ({leastQty} sold)";
                            }
                            else
                            {
                                leastsoldlbl.Text = "None yet";
                            }
                        }

                        
                        productlistnum.Refresh();
                        lowstocksnum.Refresh();
                        nostocksnum.Refresh();
                        invcapitalnum.Refresh();
                        grossrevnum.Refresh();
                        laborrevnum.Refresh();
                        oplossesnum.Refresh();
                        grossprofitnum.Refresh();
                        mostsoldlbl.Refresh();
                        leastsoldlbl.Refresh();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Stats Update Error: " + ex.Message,
                                "Debug Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }












        //------------------------------------------------------ SEARCH SECTION -----------------------------------------------------------


        //========================
        //SEARCH (NOW CALLED PRODUCTS) BUTTON
        //========================
        private void searchbtn_Click(object sender, EventArgs e)
        {
            SetActiveButton(searchbtn);
            ShowPanel(searchcont);
            SetupSearchGridStyle();
            LoadProductsToSearchGrid();
        }

        //========================
        // SEARCH / PRODUCTS AUTO-FILTER STATE
        //========================
        private bool _searchFiltersInitialized = false;
        private bool _isUpdatingSearchFilters = false;

        private void EnsureSearchFiltersInitialized()
        {
            if (!_searchFiltersInitialized)
            {
                categorydrop.SelectedIndexChanged -= categorydrop_SelectedIndexChanged;
                categorydrop.SelectedIndexChanged += categorydrop_SelectedIndexChanged;

                subcategorydrop.SelectedIndexChanged -= subcategorydrop_SelectedIndexChanged;
                subcategorydrop.SelectedIndexChanged += subcategorydrop_SelectedIndexChanged;

                searchbartxtbox.TextChanged -= searchbartxtbox_TextChanged;
                searchbartxtbox.TextChanged += searchbartxtbox_TextChanged;

                _searchFiltersInitialized = true;
            }

            if (categorydrop.Items.Count == 0)
            {
                _isUpdatingSearchFilters = true;
                categorydrop.Items.AddRange(new object[] { "All", "Whole Bikes", "Bike Parts", "Accessories" });
                categorydrop.SelectedIndex = 0;
                PopulateSearchSubCategories("All");
                _isUpdatingSearchFilters = false;
            }
            else if (categorydrop.SelectedIndex < 0)
            {
                _isUpdatingSearchFilters = true;
                categorydrop.SelectedIndex = 0;
                PopulateSearchSubCategories(categorydrop.SelectedItem?.ToString() ?? "All");
                _isUpdatingSearchFilters = false;
            }
        }

        //========================
        // SEARCHBAR FUNCTION (WORKS WITH DROPDOWNS)
        //========================
        private void searchbartxtbox_TextChanged(object sender, EventArgs e)
        {
            if (_isUpdatingSearchFilters) return;
            LoadProductsToSearchGrid();
        }


        //========================
        // SEARCH CATEGORY DROPDOWN FUNCTION (AUTO-CASCADES & FILTERS)
        //========================
        private void categorydrop_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdatingSearchFilters) return;

            _isUpdatingSearchFilters = true;
            string selectedCategory = categorydrop.SelectedItem?.ToString() ?? "All";
            PopulateSearchSubCategories(selectedCategory);
            _isUpdatingSearchFilters = false;

            // Reload grid keeping the new category, "All" subcategory, AND current searchbartxtbox text
            LoadProductsToSearchGrid();
        }

        private void PopulateSearchSubCategories(string category)
        {
            subcategorydrop.Items.Clear();
            subcategorydrop.Items.Add("All");

            switch (category)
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

                case "All":
                    break;
            }

            subcategorydrop.SelectedIndex = 0;
        }

        //========================
        // SEARCH SUB-CATEGORY DROPDOWN FUNCTION (AUTO-FILTERS)
        //========================
        private void subcategorydrop_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdatingSearchFilters) return;

            // Reload grid keeping current category, selected subcategory, AND current searchbartxtbox text
            LoadProductsToSearchGrid();
        }

        //=======================
        //FILTER SEARCH RESULT BUTTON
        //=======================


        //========================
        // LOAD PRODUCTS TO SEARCH / PRODUCTS GRID
        //========================
        private void LoadProductsToSearchGrid()
        {
            EnsureSearchFiltersInitialized();

            bool isAdmin = string.Equals(currentUserRole, "Admin", StringComparison.OrdinalIgnoreCase) ||
                           string.Equals(currentUserRole, "Owner", StringComparison.OrdinalIgnoreCase);

            string query = @"SELECT 
        ProductID,
        ProductName,
        Category,
        SubCategory,
        Capital, 
        Price,
        Stocks,
        ImagePath,
        CASE 
            WHEN IsActive = 1 THEN 'Active'
            ELSE 'Deactivated'
        END AS Status
     FROM Products
     WHERE 1 = 1 AND ProductName <> 'Repair Service (No Parts)'";

            if (!isAdmin)
            {
                query += " AND IsActive = 1";
                
            }

            List<SqlParameter> parameters = new List<SqlParameter>();

            // Use SelectedItem first so custom ComboBoxes never lag behind .Text during SelectedIndexChanged
            string selectedCat = categorydrop.SelectedItem?.ToString() ?? categorydrop.Text;
            if (!string.IsNullOrEmpty(selectedCat) && !string.Equals(selectedCat, "All", StringComparison.OrdinalIgnoreCase))
            {
                query += " AND Category = @Category";
                parameters.Add(new SqlParameter("@Category", selectedCat));
            }

            string selectedSubCat = subcategorydrop.SelectedItem?.ToString() ?? subcategorydrop.Text;
            if (!string.IsNullOrEmpty(selectedSubCat) && !string.Equals(selectedSubCat, "All", StringComparison.OrdinalIgnoreCase))
            {
                query += " AND SubCategory = @SubCategory";
                parameters.Add(new SqlParameter("@SubCategory", selectedSubCat));
            }

            string searchKeyword = searchbartxtbox.Text.Trim();
            if (!string.IsNullOrEmpty(searchKeyword))
            {
                query += " AND (ProductName LIKE @Search OR CAST(ProductID AS VARCHAR(20)) LIKE @Search)";
                parameters.Add(new SqlParameter("@Search", "%" + searchKeyword + "%"));
            }

            searchresultgrid.DataSource = DB.GetTable(query, parameters.ToArray());
            ApplyProductGridRoleVisibility(searchresultgrid);

            searchresultgrid.Columns["ProductID"].HeaderText = "ID";
            searchresultgrid.Columns["ProductID"].Width = 40;
            searchresultgrid.Columns["ProductName"].HeaderText = "Product Name";
            searchresultgrid.Columns["Category"].HeaderText = "Category";
            searchresultgrid.Columns["SubCategory"].HeaderText = "Sub-Category";
            searchresultgrid.Columns["Price"].HeaderText = "Price (PHP)";
            searchresultgrid.Columns["Price"].DefaultCellStyle.Format = "N2";
            searchresultgrid.Columns["Stocks"].HeaderText = "Stock Level";
            searchresultgrid.Columns["ImagePath"].Visible = false;

            searchresultgrid.Refresh();
            SetupSearchGridStyle();
            UpdateDeactProductButtonText();
            deactproduct.Visible = isAdmin;
        }

        private void SetupSearchGridStyle()
        {

            searchresultgrid.BackgroundColor = Color.White;
            searchresultgrid.BorderStyle = BorderStyle.None;
            searchresultgrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            searchresultgrid.RowHeadersVisible = false;
            searchresultgrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            searchresultgrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            searchresultgrid.MultiSelect = true;
            searchresultgrid.ReadOnly = true;
            searchresultgrid.AllowUserToAddRows = false;

            searchresultgrid.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            searchresultgrid.DefaultCellStyle.BackColor = Color.White;
            searchresultgrid.DefaultCellStyle.ForeColor = Color.Black;
            searchresultgrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(12, 17, 44);
            searchresultgrid.DefaultCellStyle.SelectionForeColor = Color.White;

            searchresultgrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            searchresultgrid.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            searchresultgrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            searchresultgrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            searchresultgrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.Black;

            searchresultgrid.EnableHeadersVisualStyles = false;
            searchresultgrid.RowTemplate.Height = 40;

        }

        //========================
        //STOCK-IN AND STOCK-OUT FUNCTION
        //========================
        private void searchstockin_Click(object sender, EventArgs e) => OpenSearchLogInfoForm("Stock-in");
        private void searchstockout_Click(object sender, EventArgs e) => OpenSearchLogInfoForm("Stock-out");

        private void OpenSearchLogInfoForm(string action)
        {
            if (searchresultgrid.SelectedRows.Count == 0)
            {
                ProductNoSelect productnoselect = new ProductNoSelect("Please select at least one product.");
                productnoselect.ShowDialog();
                return;
            }

            List<DataGridViewRow> activeRows = new List<DataGridViewRow>();
            foreach (DataGridViewRow row in searchresultgrid.SelectedRows)
            {
                if (IsProductActive(row))
                {
                    activeRows.Add(row);
                }
            }

            if (activeRows.Count == 0)
            {
               DeactivatedProductsPrompt deactprod = new DeactivatedProductsPrompt();
                deactprod.ShowDialog();
                return;
            }

            if (action == "Stock-out")
            {
                foreach (DataGridViewRow row in activeRows)
                {
                    int currentStock = Convert.ToInt32(row.Cells["Stocks"].Value);
                    if (currentStock <= 0)
                    {
                        StockoutZeroStock stockoutzerostock = new StockoutZeroStock("Cannot stockout selected product(s) because it has 0 stocks.");
                        stockoutzerostock.ShowDialog();
                        return;
                    }
                }
            }

            DataTable selectedItems = new DataTable();
            selectedItems.Columns.Add("ProductID");
            selectedItems.Columns.Add("ProductName");
            selectedItems.Columns.Add("Stocks");
            selectedItems.Columns.Add("Capital");
            selectedItems.Columns.Add("Price");

            foreach (DataGridViewRow row in activeRows)
            {
                selectedItems.Rows.Add(
                    row.Cells["ProductID"].Value,
                    row.Cells["ProductName"].Value,
                    row.Cells["Stocks"].Value,
                    row.Cells["Capital"].Value,
                    row.Cells["Price"].Value
                );
            }

            LaunchOrAppendLogInfoForm(selectedItems, action);
        }

        //==========================
        //EDIT AND DEACTIVATE PRODUCTS
        //==========================

        private void editproductbtn_Click(object sender, EventArgs e)
        {
            
          
            if (searchresultgrid.SelectedRows.Count == 0)
            {
                ProductNoSelect noselect = new ProductNoSelect("Please select at least one product.");
                noselect.ShowDialog();
                return;
            }

            
            using (EditProduct editForm = new EditProduct(searchresultgrid.SelectedRows))
            {
                editForm.ShowDialog();
            }

            RefreshAllGridsAfterFormClose();

        }

        private void searchresultgrid_SelectionChanged(object sender, EventArgs e)
        {
            UpdateDeactProductButtonText();
            deactproduct.Refresh();
        }

        private void UpdateDeactProductButtonText()
        {
            if (searchresultgrid.SelectedRows.Count == 0 || !searchresultgrid.Columns.Contains("Status"))
            {
                deactproduct.Text = "Deactivate";
                return;
            }

            DataGridViewRow row = searchresultgrid.SelectedRows[0];
            string status = row.Cells["Status"].Value?.ToString();
            bool isActive = string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase);

            deactproduct.Text = isActive ? "Deactivate" : "Activate";
            deactproduct.Refresh();
        }

        private void deactproduct_Click(object sender, EventArgs e)
        {
            if (searchresultgrid.SelectedRows.Count == 0)
            {
                ProductNoSelect noselect = new ProductNoSelect("Please select at least one product.");
                noselect.ShowDialog();

                return;
            }

            DataGridViewRow primaryRow = searchresultgrid.SelectedRows[0];
            string status = primaryRow.Cells["Status"].Value?.ToString();
            bool isActive = string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase);

            bool newStatus = !isActive;
            string actionText = isActive ? "deactivate" : "activate";
            string titleText = isActive ? "Confirm Deactivation" : "Confirm Activation";

            string confirmMessage;
            if (searchresultgrid.SelectedRows.Count == 1)
            {
                string productName = primaryRow.Cells["ProductName"].Value?.ToString();
                confirmMessage = $"Are you sure you want to {actionText} \"{productName}\"?";
            }
            else
            {
                confirmMessage = $"Are you sure you want to {actionText} {searchresultgrid.SelectedRows.Count} selected products?";
            }

            DialogResult confirm = MessageBox.Show(
                confirmMessage,
                titleText,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                foreach (DataGridViewRow row in searchresultgrid.SelectedRows)
                {
                    int productId = Convert.ToInt32(row.Cells["ProductID"].Value);

                    string query = "UPDATE Products SET IsActive = @IsActive WHERE ProductID = @ProductID";
                    SqlParameter[] parameters = new SqlParameter[]
                    {
                new SqlParameter("@IsActive", newStatus),
                new SqlParameter("@ProductID", productId)
                    };

                    DB.ExecuteNonQuery(query, parameters);
                }

                string pastTense = newStatus ? "activated" : "deactivated";
                MessageBox.Show(
                    searchresultgrid.SelectedRows.Count == 1
                        ? $"Product has been {pastTense}."
                        : $"Selected products have been {pastTense}.",
                    "Product Status Updated",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LoadProductsToSearchGrid();
                RefreshAllGridsAfterFormClose();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating product status: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }






        //---------------------------------------------- LOW STOCK SECTION -------------------------------------------------------
        private void lowbtn_Click(object sender, EventArgs e)
        {
            SetActiveButton(lowbtn);
            ShowPanel(lowcont);
            LoadProductsToLowStockGrid();
            SetupLowStockGridStyle();
        }


        //===============================
        // DISPLAY PRODUCTS TO LOW STOCK GRID
        //===============================

        private bool _lowStockFiltersInitialized = false;
        private bool _isUpdatingLowStockFilters = false;

        private void PopulateProductSubCategories(ComboBox subCatCombo, string category)
        {
            subCatCombo.Items.Clear();
            subCatCombo.Items.Add("All");

            switch (category)
            {
                case "Whole Bikes":
                    subCatCombo.Items.Add("Mountain Bikes");
                    subCatCombo.Items.Add("Road Bikes");
                    subCatCombo.Items.Add("Fixie Bikes");
                    subCatCombo.Items.Add("Gravel Bikes");
                    subCatCombo.Items.Add("Kids Bikes");
                    subCatCombo.Items.Add("Folding Bikes");
                    subCatCombo.Items.Add("BMX Bikes");
                    subCatCombo.Items.Add("Electric Bikes");
                    subCatCombo.Items.Add("Fat Bikes");
                    break;

                case "Bike Parts":
                    subCatCombo.Items.Add("Framesets");
                    subCatCombo.Items.Add("Cockpit");
                    subCatCombo.Items.Add("Wheelsets");
                    subCatCombo.Items.Add("Drivetrain");
                    subCatCombo.Items.Add("Braking System");
                    subCatCombo.Items.Add("Miscellaneous");
                    break;

                case "Accessories":
                    subCatCombo.Items.Add("Safety Gear");
                    subCatCombo.Items.Add("Bike Attachments");
                    subCatCombo.Items.Add("Security");
                    subCatCombo.Items.Add("Storage");
                    subCatCombo.Items.Add("Maintenance");
                    subCatCombo.Items.Add("Miscellaneous");
                    break;

                case "All":
                    break;
            }

            subCatCombo.SelectedIndex = 0;
        }
        //========================
        // LOW STOCK FILTER INITIALIZATION & HANDLERS
        //========================
        private void EnsureLowStockFiltersInitialized()
        {
            if (!_lowStockFiltersInitialized)
            {
                lowstockcat.SelectedIndexChanged -= lowstockcat_SelectedIndexChanged;
                lowstockcat.SelectedIndexChanged += lowstockcat_SelectedIndexChanged;

                lowstocksubcat.SelectedIndexChanged -= lowstocksubcat_SelectedIndexChanged;
                lowstocksubcat.SelectedIndexChanged += lowstocksubcat_SelectedIndexChanged;

                lowstocksearch.TextChanged -= lowstocksearch_TextChanged;
                lowstocksearch.TextChanged += lowstocksearch_TextChanged;

                _lowStockFiltersInitialized = true;
            }

            if (lowstockcat.Items.Count == 0)
            {
                _isUpdatingLowStockFilters = true;
                lowstockcat.Items.AddRange(new object[] { "All", "Whole Bikes", "Bike Parts", "Accessories" });
                lowstockcat.SelectedIndex = 0;
                PopulateProductSubCategories(lowstocksubcat, "All");
                _isUpdatingLowStockFilters = false;
            }
            else if (lowstockcat.SelectedIndex < 0)
            {
                _isUpdatingLowStockFilters = true;
                lowstockcat.SelectedIndex = 0;
                PopulateProductSubCategories(lowstocksubcat, lowstockcat.SelectedItem?.ToString() ?? "All");
                _isUpdatingLowStockFilters = false;
            }
        }

        private void lowstocksearch_TextChanged(object sender, EventArgs e)
        {
            if (_isUpdatingLowStockFilters) return;
            LoadProductsToLowStockGrid();
        }

        private void lowstockcat_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdatingLowStockFilters) return;

            _isUpdatingLowStockFilters = true;
            string selectedCategory = lowstockcat.SelectedItem?.ToString() ?? "All";
            PopulateProductSubCategories(lowstocksubcat, selectedCategory);
            _isUpdatingLowStockFilters = false;

            LoadProductsToLowStockGrid();
        }

        private void lowstocksubcat_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdatingLowStockFilters) return;
            LoadProductsToLowStockGrid();
        }

        private void LoadProductsToLowStockGrid()
        {
            EnsureLowStockFiltersInitialized();

            bool isAdmin = string.Equals(currentUserRole, "Admin", StringComparison.OrdinalIgnoreCase) ||
                           string.Equals(currentUserRole, "Owner", StringComparison.OrdinalIgnoreCase);

            string query = @"SELECT 
        ProductID, 
        ProductName, 
        Category, 
        SubCategory, 
        Capital, 
        Price, 
        Stocks, 
        CASE WHEN IsActive = 1 THEN 'Active' ELSE 'Deactivated' END AS Status 
     FROM Products 
    WHERE Stocks > 0 AND Stocks < 3 AND ProductName <> 'Repair Service (No Parts)'";

            if (!isAdmin)
            {
                query += " AND IsActive = 1";
                
            }

            List<SqlParameter> parameters = new List<SqlParameter>();

            string selectedCat = lowstockcat.SelectedItem?.ToString() ?? lowstockcat.Text;
            if (!string.IsNullOrEmpty(selectedCat) && !string.Equals(selectedCat, "All", StringComparison.OrdinalIgnoreCase))
            {
                query += " AND Category = @Category";
                parameters.Add(new SqlParameter("@Category", selectedCat));
            }

            string selectedSubCat = lowstocksubcat.SelectedItem?.ToString() ?? lowstocksubcat.Text;
            if (!string.IsNullOrEmpty(selectedSubCat) && !string.Equals(selectedSubCat, "All", StringComparison.OrdinalIgnoreCase))
            {
                query += " AND SubCategory = @SubCategory";
                parameters.Add(new SqlParameter("@SubCategory", selectedSubCat));
            }

            string searchKeyword = lowstocksearch.Text.Trim();
            if (!string.IsNullOrEmpty(searchKeyword))
            {
                query += " AND (ProductName LIKE @Search OR CAST(ProductID AS VARCHAR(20)) LIKE @Search)";
                parameters.Add(new SqlParameter("@Search", "%" + searchKeyword + "%"));
            }

            try
            {
                lowstockgrid.DataSource = DB.GetTable(query, parameters.ToArray());
                ApplyProductGridRoleVisibility(lowstockgrid);

                lowstockgrid.Columns["ProductID"].HeaderText = "ID";
                lowstockgrid.Columns["ProductID"].Width = 40;
                lowstockgrid.Columns["ProductName"].HeaderText = "Product Name";
                lowstockgrid.Columns["Category"].HeaderText = "Category";
                lowstockgrid.Columns["SubCategory"].HeaderText = "Sub-Category";
                lowstockgrid.Columns["Price"].HeaderText = "Price (PHP)";
                lowstockgrid.Columns["Price"].DefaultCellStyle.Format = "N2";
                lowstockgrid.Columns["Stocks"].HeaderText = "Stock Level";

                lowstockgrid.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading low stock items: " + ex.Message);
            }
        }

        //========================
        //LOW STOCK GRID DESIGN
        //========================
        private void SetupLowStockGridStyle()
        {

            lowstockgrid.BackgroundColor = Color.White;
            lowstockgrid.BorderStyle = BorderStyle.None;
            lowstockgrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            lowstockgrid.RowHeadersVisible = false;
            lowstockgrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            lowstockgrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            lowstockgrid.MultiSelect = true;
            lowstockgrid.ReadOnly = true;
            lowstockgrid.AllowUserToAddRows = false;
 
            lowstockgrid.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lowstockgrid.DefaultCellStyle.BackColor = Color.White;
            lowstockgrid.DefaultCellStyle.ForeColor = Color.Black;
            lowstockgrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(12, 17, 44);
            lowstockgrid.DefaultCellStyle.SelectionForeColor = Color.White;

            lowstockgrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lowstockgrid.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            lowstockgrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            lowstockgrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            lowstockgrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.Black;

            lowstockgrid.EnableHeadersVisualStyles = false;
            lowstockgrid.RowTemplate.Height = 40;
        }


        //========================
        //STOCK-IN AND STOCK-OUT FUNCTION
        //========================
        private void lowstockin_Click(object sender, EventArgs e) => OpenLowStockLogInfoForm("Stock-in");
        private void lowstockout_Click(object sender, EventArgs e) => OpenLowStockLogInfoForm("Stock-out");


        private void OpenLowStockLogInfoForm(string action)
        {
            if (lowstockgrid.SelectedRows.Count == 0)
            {
                ProductNoSelect productnoselect = new ProductNoSelect("Please select at least one product.");
                productnoselect.ShowDialog();
                return;
            }

            List<DataGridViewRow> activeRows = new List<DataGridViewRow>();
            foreach (DataGridViewRow row in lowstockgrid.SelectedRows)
            {
                if (IsProductActive(row))
                {
                    activeRows.Add(row);
                }
            }

            if (activeRows.Count == 0)
            {
                DeactivatedProductsPrompt deactprod = new DeactivatedProductsPrompt();
                deactprod.ShowDialog();
                
                return;
            }

            if (action == "Stock-out")
            {
                foreach (DataGridViewRow row in activeRows)
                {
                    int currentStock = Convert.ToInt32(row.Cells["Stocks"].Value);
                    if (currentStock <= 0)
                    {
                        StockoutZeroStock stockoutzerostock = new StockoutZeroStock("Cannot stockout selected product(s) because it has 0 stocks.");
                        stockoutzerostock.ShowDialog();
                        return;
                    }
                }
            }

            DataTable selectedItems = new DataTable();
            selectedItems.Columns.Add("ProductID");
            selectedItems.Columns.Add("ProductName");
            selectedItems.Columns.Add("Stocks");
            selectedItems.Columns.Add("Capital");
            selectedItems.Columns.Add("Price");

            foreach (DataGridViewRow row in activeRows)
            {
                selectedItems.Rows.Add(
                    row.Cells["ProductID"].Value,
                    row.Cells["ProductName"].Value,
                    row.Cells["Stocks"].Value,
                    row.Cells["Capital"].Value,
                    row.Cells["Price"].Value
                );
            }

            LaunchOrAppendLogInfoForm(selectedItems, action);
        }














        //------------------------------------------------- NO STOCK SECTION ------------------------------------------------------
        private void nobtn_Click(object sender, EventArgs e)
        {
            SetActiveButton(nobtn);
            ShowPanel(nocont);
            LoadProductsToNoStockGrid();
            SetupNoStockGridStyle();
        }


        //========================
        //DISPLAY PRODUCTS TO NO STOCK GRID
        //========================

        private bool _noStockFiltersInitialized = false;
        private bool _isUpdatingNoStockFilters = false;

        //========================
        // NO STOCK FILTER INITIALIZATION & HANDLERS
        //========================
        private void EnsureNoStockFiltersInitialized()
        {
            if (!_noStockFiltersInitialized)
            {
                nostockcat.SelectedIndexChanged -= nostockcat_SelectedIndexChanged;
                nostockcat.SelectedIndexChanged += nostockcat_SelectedIndexChanged;

                nostocksubcat.SelectedIndexChanged -= nostocksubcat_SelectedIndexChanged;
                nostocksubcat.SelectedIndexChanged += nostocksubcat_SelectedIndexChanged;

                nostocksearch.TextChanged -= nostocksearch_TextChanged;
                nostocksearch.TextChanged += nostocksearch_TextChanged;

                _noStockFiltersInitialized = true;
            }

            if (nostockcat.Items.Count == 0)
            {
                _isUpdatingNoStockFilters = true;
                nostockcat.Items.AddRange(new object[] { "All", "Whole Bikes", "Bike Parts", "Accessories" });
                nostockcat.SelectedIndex = 0;
                PopulateProductSubCategories(nostocksubcat, "All");
                _isUpdatingNoStockFilters = false;
            }
            else if (nostockcat.SelectedIndex < 0)
            {
                _isUpdatingNoStockFilters = true;
                nostockcat.SelectedIndex = 0;
                PopulateProductSubCategories(nostocksubcat, nostockcat.SelectedItem?.ToString() ?? "All");
                _isUpdatingNoStockFilters = false;
            }
        }

        private void nostocksearch_TextChanged(object sender, EventArgs e)
        {
            if (_isUpdatingNoStockFilters) return;
            LoadProductsToNoStockGrid();
        }

        private void nostockcat_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdatingNoStockFilters) return;

            _isUpdatingNoStockFilters = true;
            string selectedCategory = nostockcat.SelectedItem?.ToString() ?? "All";
            PopulateProductSubCategories(nostocksubcat, selectedCategory);
            _isUpdatingNoStockFilters = false;

            LoadProductsToNoStockGrid();
        }

        private void nostocksubcat_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdatingNoStockFilters) return;
            LoadProductsToNoStockGrid();
        }

        private void LoadProductsToNoStockGrid()
        {
            EnsureNoStockFiltersInitialized();

            bool isAdmin = string.Equals(currentUserRole, "Admin", StringComparison.OrdinalIgnoreCase) ||
                           string.Equals(currentUserRole, "Owner", StringComparison.OrdinalIgnoreCase);

            string query = @"SELECT 
        ProductID, 
        ProductName, 
        Category, 
        SubCategory, 
        Capital, 
        Price, 
        Stocks, 
        CASE WHEN IsActive = 1 THEN 'Active' ELSE 'Deactivated' END AS Status 
     FROM Products 
     WHERE Stocks = 0 AND ProductName <> 'Repair Service (No Parts)'";

            if (!isAdmin)
            {
                query += " AND IsActive = 1";
                
            }

            List<SqlParameter> parameters = new List<SqlParameter>();

            string selectedCat = nostockcat.SelectedItem?.ToString() ?? nostockcat.Text;
            if (!string.IsNullOrEmpty(selectedCat) && !string.Equals(selectedCat, "All", StringComparison.OrdinalIgnoreCase))
            {
                query += " AND Category = @Category";
                parameters.Add(new SqlParameter("@Category", selectedCat));
            }

            string selectedSubCat = nostocksubcat.SelectedItem?.ToString() ?? nostocksubcat.Text;
            if (!string.IsNullOrEmpty(selectedSubCat) && !string.Equals(selectedSubCat, "All", StringComparison.OrdinalIgnoreCase))
            {
                query += " AND SubCategory = @SubCategory";
                parameters.Add(new SqlParameter("@SubCategory", selectedSubCat));
            }

            string searchKeyword = nostocksearch.Text.Trim();
            if (!string.IsNullOrEmpty(searchKeyword))
            {
                query += " AND (ProductName LIKE @Search OR CAST(ProductID AS VARCHAR(20)) LIKE @Search)";
                parameters.Add(new SqlParameter("@Search", "%" + searchKeyword + "%"));
            }

            try
            {
                nostockgrid.DataSource = DB.GetTable(query, parameters.ToArray());
                ApplyProductGridRoleVisibility(nostockgrid);

                nostockgrid.Columns["ProductID"].HeaderText = "ID";
                nostockgrid.Columns["ProductID"].Width = 40;
                nostockgrid.Columns["ProductName"].HeaderText = "Product Name";
                nostockgrid.Columns["Category"].HeaderText = "Category";
                nostockgrid.Columns["SubCategory"].HeaderText = "Sub-Category";
                nostockgrid.Columns["Price"].HeaderText = "Price (PHP)";
                nostockgrid.Columns["Price"].DefaultCellStyle.Format = "N2";
                nostockgrid.Columns["Stocks"].HeaderText = "Stock Level";

                nostockgrid.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading no stock items: " + ex.Message);
            }
        }


        //========================
        //NO STOCK GRID DESIGN
        //========================
        private void SetupNoStockGridStyle()
        {

            nostockgrid.BackgroundColor = Color.White;
            nostockgrid.BorderStyle = BorderStyle.None;
            nostockgrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            nostockgrid.RowHeadersVisible = false;
            nostockgrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            nostockgrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            nostockgrid.MultiSelect = true;
            nostockgrid.ReadOnly = true;
            nostockgrid.AllowUserToAddRows = false;

            nostockgrid.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            nostockgrid.DefaultCellStyle.BackColor = Color.White;
            nostockgrid.DefaultCellStyle.ForeColor = Color.Black;
            nostockgrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(10, 17, 44);
            nostockgrid.DefaultCellStyle.SelectionForeColor = Color.White;

            nostockgrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            nostockgrid.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            nostockgrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            nostockgrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            nostockgrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.Black;

            nostockgrid.EnableHeadersVisualStyles = false;
            nostockgrid.RowTemplate.Height = 40;
        }


        //========================
        //STOCK-IN AND FUNCTION
        //========================
        private void nostockin_Click(object sender, EventArgs e) => OpenNoStockLogInfoForm("Stock-in");


        private void OpenNoStockLogInfoForm(string action)
        {
            if (nostockgrid.SelectedRows.Count == 0)
            {
                ProductNoSelect productnoselect = new ProductNoSelect("Please select at least one product.");
                productnoselect.ShowDialog();
                return;
            }

            List<DataGridViewRow> activeRows = new List<DataGridViewRow>();
            foreach (DataGridViewRow row in nostockgrid.SelectedRows)
            {
                if (IsProductActive(row))
                {
                    activeRows.Add(row);
                }
            }

            if (activeRows.Count == 0)
            {
               DeactivatedProductsPrompt deactprod = new DeactivatedProductsPrompt();
            deactprod.ShowDialog();
                return;
            }

            DataTable selectedItems = new DataTable();
            selectedItems.Columns.Add("ProductID");
            selectedItems.Columns.Add("ProductName");
            selectedItems.Columns.Add("Stocks");
            selectedItems.Columns.Add("Capital");
            selectedItems.Columns.Add("Price");

            foreach (DataGridViewRow row in activeRows)
            {
                selectedItems.Rows.Add(
                    row.Cells["ProductID"].Value,
                    row.Cells["ProductName"].Value,
                    row.Cells["Stocks"].Value,
                    row.Cells["Capital"].Value,
                    row.Cells["Price"].Value
                );
            }

            LaunchOrAppendLogInfoForm(selectedItems, action);
        }




















        //--------------------------------------------- LOGS SECTION -----------------------------------------------------------


        private void logsbtn_Click(object sender, EventArgs e)
        {
            SetActiveButton(logsbtn);
            ShowPanel(logscont);
            SetupLogsGridStyle();
            LoadProductsToLogsGrid();
            InitializeLogsSection();

        }




        //========================
        //LOGS EXPORT AND CLEAR BUTTON DESIGN
        //========================
        private Color originalBaseColor = Color.FromArgb(12, 17, 44);
        private Color originalTextColor = Color.White;
        private void exportbtn_MouseDown(object sender, MouseEventArgs e)
        {
            exportbtn.BaseColor = Color.White;
            exportbtn.ForeColor = Color.FromArgb(12, 17, 44);
        }

        private void exportbtn_MouseUp(object sender, MouseEventArgs e)
        {
            exportbtn.BaseColor = originalBaseColor;
            exportbtn.ForeColor = originalTextColor;
        }


        //========================
        // LOGS FILTER & ANALYTICS STATE
        //========================
        private bool _logsEventsInitialized = false;
        private bool _isUpdatingLogsFilters = false;
        private string _loadedLogsFilterRole = null;

        private string _defaultAnalyticsTitle = null;
        private string _defaultAnalyticsSubtitle = null;
        private string _defaultInventoryTitle = null;
        private string _defaultFinancialTitle = null;


        private void InitializeLogsSection()
        {
            // Cache original designer label texts once so switching roles in the same session restores them
            if (_defaultAnalyticsTitle == null && analyticstitle != null) _defaultAnalyticsTitle = analyticstitle.Text;
            if (_defaultAnalyticsSubtitle == null && analyticssubtitle != null) _defaultAnalyticsSubtitle = analyticssubtitle.Text;
            if (_defaultInventoryTitle == null && inventorytitle != null) _defaultInventoryTitle = inventorytitle.Text;
            if (_defaultFinancialTitle == null && financialtitle != null) _defaultFinancialTitle = financialtitle.Text;

            if (!_logsEventsInitialized)
            {
                logscategdrop.SelectedIndexChanged -= logscategdrop_SelectedIndexChanged;
                logscategdrop.SelectedIndexChanged += logscategdrop_SelectedIndexChanged;

                logssubcategdrop.SelectedIndexChanged -= logssubcategdrop_SelectedIndexChanged;
                logssubcategdrop.SelectedIndexChanged += logssubcategdrop_SelectedIndexChanged;

                transactype.SelectedIndexChanged -= transactype_SelectedIndexChanged;
                transactype.SelectedIndexChanged += transactype_SelectedIndexChanged;

                fromdtp.ValueChanged -= LogsDateFilter_ValueChanged;
                fromdtp.ValueChanged += LogsDateFilter_ValueChanged;

                todtp.ValueChanged -= LogsDateFilter_ValueChanged;
                todtp.ValueChanged += LogsDateFilter_ValueChanged;

                financialgenerate.Click -= financialgenerate_Click;
                financialgenerate.Click += financialgenerate_Click;

                _logsEventsInitialized = true;
            }

            // Ensure Category dropdown has default items if not populated in Designer
            if (logscategdrop.Items.Count == 0)
            {
                _isUpdatingLogsFilters = true;
                logscategdrop.Items.AddRange(new object[] { "All", "Whole Bikes", "Bike Parts", "Accessories" });
                logscategdrop.SelectedIndex = 0;
                PopulateLogsSubCategories("All");
                _isUpdatingLogsFilters = false;
            }

            // Populate Transaction Type dropdown strictly based on logged-in user role
            if (!string.Equals(_loadedLogsFilterRole, currentUserRole, StringComparison.OrdinalIgnoreCase))
            {
                PopulateLogsTransactionTypesByRole();
                _loadedLogsFilterRole = currentUserRole;
            }

            ApplyLogsRoleRestrictions();
        }

        private void PopulateLogsTransactionTypesByRole()
        {
            _isUpdatingLogsFilters = true;
            transactype.Items.Clear();

            bool isAdminOrOwner = string.Equals(currentUserRole, "Admin", StringComparison.OrdinalIgnoreCase) ||
                                  string.Equals(currentUserRole, "Owner", StringComparison.OrdinalIgnoreCase);
            bool isStaff = string.Equals(currentUserRole, "Staff", StringComparison.OrdinalIgnoreCase);
            bool isMechanic = string.Equals(currentUserRole, "Mechanic", StringComparison.OrdinalIgnoreCase);

            if (isAdminOrOwner)
            {
                transactype.Items.Add("All");
                transactype.Items.Add("Retail Checkout");
                transactype.Items.Add("Repair");
                transactype.Items.Add("Replenish Stocks");
                transactype.Items.Add("Customer Returns");
                transactype.Items.Add("Damaged / Lost");
            }
            else if (isStaff)
            {
                transactype.Items.Add("All");
                transactype.Items.Add("Retail Checkout");
                transactype.Items.Add("Customer Returns");
            }
            else if (isMechanic)
            {
                transactype.Items.Add("Repair");
            }

            if (transactype.Items.Count > 0)
            {
                transactype.SelectedIndex = 0;
            }

            _isUpdatingLogsFilters = false;
        }

        private bool IsRestrictedLogsRole()
        {
            return string.Equals(currentUserRole, "Mechanic", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(currentUserRole, "Staff", StringComparison.OrdinalIgnoreCase);
        }

        private void ApplyLogsRoleRestrictions()
        {
            bool isRestricted = IsRestrictedLogsRole();

            if (isRestricted)
            {
                inventorycap.Text = "-";
                grossrev.Text = "-";
                oploss.Text = "-";
                laborrev.Text = "-";
                grossprof.Text = "-";

                analyticstitle.Text = "-";
                analyticssubtitle.Text = "-";
                inventorytitle.Text = "-";
                financialtitle.Text = "-";

                financialgenerate.Visible = false;
                exportbtn.Visible = false;
            }
            else
            {
                if (_defaultAnalyticsTitle != null) analyticstitle.Text = _defaultAnalyticsTitle;
                if (_defaultAnalyticsSubtitle != null) analyticssubtitle.Text = _defaultAnalyticsSubtitle;
                if (_defaultInventoryTitle != null) inventorytitle.Text = _defaultInventoryTitle;
                if (_defaultFinancialTitle != null) financialtitle.Text = _defaultFinancialTitle;

                financialgenerate.Visible = true;
                exportbtn.Visible = true;
            }

            if (logsgrid.Columns.Contains("Capital"))
            {
                
                logsgrid.Columns["Capital"].Visible = !isRestricted;
            }
        }

        //========================
        //LOGS CATEGORY DROPDOWN FUNCTION
        //========================
        private void logscategdrop_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdatingLogsFilters) return;

            _isUpdatingLogsFilters = true;
            string selectedCat = logscategdrop.SelectedItem?.ToString() ?? "All";
            PopulateLogsSubCategories(selectedCat);
            _isUpdatingLogsFilters = false;

            ApplyLogsFilters();
        }

        private void PopulateLogsSubCategories(string category)
        {
            logssubcategdrop.Items.Clear();
            logssubcategdrop.Items.Add("All");

            switch (category)
            {
                case "Whole Bikes":
                    logssubcategdrop.Items.Add("Mountain Bikes");
                    logssubcategdrop.Items.Add("Road Bikes");
                    logssubcategdrop.Items.Add("Fixie Bikes");
                    logssubcategdrop.Items.Add("Gravel Bikes");
                    logssubcategdrop.Items.Add("Kids Bikes");
                    logssubcategdrop.Items.Add("Folding Bikes");
                    logssubcategdrop.Items.Add("BMX Bikes");
                    logssubcategdrop.Items.Add("Electric Bikes");
                    logssubcategdrop.Items.Add("Fat Bikes");
                    break;

                case "Bike Parts":
                    logssubcategdrop.Items.Add("Framesets");
                    logssubcategdrop.Items.Add("Cockpit");
                    logssubcategdrop.Items.Add("Wheelsets");
                    logssubcategdrop.Items.Add("Drivetrain");
                    logssubcategdrop.Items.Add("Braking System");
                    logssubcategdrop.Items.Add("Miscellaneous");
                    break;

                case "Accessories":
                    logssubcategdrop.Items.Add("Safety Gear");
                    logssubcategdrop.Items.Add("Bike Attachments");
                    logssubcategdrop.Items.Add("Security");
                    logssubcategdrop.Items.Add("Storage");
                    logssubcategdrop.Items.Add("Maintenance");
                    logssubcategdrop.Items.Add("Miscellaneous");
                    break;
            }

            logssubcategdrop.SelectedIndex = 0;
        }

        private void logssubcategdrop_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdatingLogsFilters) return;
            ApplyLogsFilters();
        }

        private void transactype_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdatingLogsFilters) return;
            ApplyLogsFilters();
        }

        private void LogsDateFilter_ValueChanged(object sender, EventArgs e)
        {
            if (_isUpdatingLogsFilters) return;
            ApplyLogsFilters();
        }

        private string MapUiTransactionFilterToDb(string uiSelection)
        {
            if (string.Equals(uiSelection, "Replenish Stocks", StringComparison.OrdinalIgnoreCase))
                return "Replenish";

            if (string.Equals(uiSelection, "Customer Returns", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(uiSelection, "Customer Return", StringComparison.OrdinalIgnoreCase))
                return "Return";

            return uiSelection;
        }

        private void ApplyLogsFilters()
        {
            if (logsgrid.DataSource == null) return;

            DataTable dt = logsgrid.DataSource as DataTable;
            if (dt == null) return;

            List<string> gridFilters = new List<string>();

            // 1. Category Filter
            string category = logscategdrop.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(category) && !string.Equals(category, "All", StringComparison.OrdinalIgnoreCase))
            {
                gridFilters.Add($"Category = '{category.Replace("'", "''")}'");
            }

            // 2. Sub-Category Filter
            string subCategory = logssubcategdrop.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(subCategory) && !string.Equals(subCategory, "All", StringComparison.OrdinalIgnoreCase))
            {
                gridFilters.Add($"SubCategory = '{subCategory.Replace("'", "''")}'");
            }

            // 3. Role-Enforced Transaction Type & User Accountability Filter
            string selectedTrans = transactype.SelectedItem?.ToString();
            bool isStaff = string.Equals(currentUserRole, "Staff", StringComparison.OrdinalIgnoreCase);
            bool isMechanic = string.Equals(currentUserRole, "Mechanic", StringComparison.OrdinalIgnoreCase);

            if (string.IsNullOrEmpty(selectedTrans) || string.Equals(selectedTrans, "All", StringComparison.OrdinalIgnoreCase))
            {
                if (isStaff)
                {
                    gridFilters.Add("TransactionType IN ('Retail Checkout', 'Return')");
                }
                else if (isMechanic)
                {
                    gridFilters.Add("TransactionType = 'Repair'");
                    gridFilters.Add("TransactionType = 'Repair'");
                }
            }
            else
            {
                string dbTrans = MapUiTransactionFilterToDb(selectedTrans);
                gridFilters.Add($"TransactionType = '{dbTrans.Replace("'", "''")}'");
            }

            // Lock Staff and Mechanic strictly to transactions they personally processed;
            // Admin and Owner retain full shop-wide audit visibility across all users.
            if (isStaff || isMechanic)
            {
                gridFilters.Add($"UserID = {GlobalVariables.storeduserid}");
            }

            // 4. Date Range Filter (From & To DateTimePickers)
            DateTime? fromDate = fromdtp.Checked ? (DateTime?)fromdtp.Value.Date : null;
            DateTime? toDateExclusive = todtp.Checked ? (DateTime?)todtp.Value.Date.AddDays(1) : null;

            if (fromDate.HasValue)
            {
                gridFilters.Add($"LogDate >= #{fromDate.Value.ToString("MM/dd/yyyy HH:mm:ss", CultureInfo.InvariantCulture)}#");
            }

            if (toDateExclusive.HasValue)
            {
                gridFilters.Add($"LogDate < #{toDateExclusive.Value.ToString("MM/dd/yyyy HH:mm:ss", CultureInfo.InvariantCulture)}#");
            }

            dt.DefaultView.RowFilter = string.Join(" AND ", gridFilters);

            // 5. Compute Analytics Labels Strictly from fromdtp and todtp
            UpdateLogsDateAnalytics(dt, fromDate, toDateExclusive);
        }

        private void UpdateLogsDateAnalytics(DataTable dt, DateTime? fromDate, DateTime? toDateExclusive)
        {
            if (IsRestrictedLogsRole())
            {
                ApplyLogsRoleRestrictions();
                return;
            }

            decimal grossRevenue = 0m;
            decimal laborRevenue = 0m;
            decimal productCapitalCogs = 0m;
            decimal operationalLosses = 0m;

            foreach (DataRow row in dt.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;

                DateTime logDate = Convert.ToDateTime(row["LogDate"]);

                if (fromDate.HasValue && logDate < fromDate.Value)
                    continue;

                if (toDateExclusive.HasValue && logDate >= toDateExclusive.Value)
                    continue;

                string tType = row["TransactionType"]?.ToString() ?? string.Empty;
                int qty = row["Quantity"] != DBNull.Value ? Convert.ToInt32(row["Quantity"]) : 0;
                decimal capital = row["Capital"] != DBNull.Value ? Convert.ToDecimal(row["Capital"]) : 0m;
                decimal laborFee = row["LaborFee"] != DBNull.Value ? Convert.ToDecimal(row["LaborFee"]) : 0m;
                decimal totalPrice = row["TotalPrice"] != DBNull.Value ? Convert.ToDecimal(row["TotalPrice"]) : 0m;

                if (string.Equals(tType, "Retail Checkout", StringComparison.OrdinalIgnoreCase))
                {
                    grossRevenue += totalPrice;
                    productCapitalCogs += (capital * qty);
                }
                else if (string.Equals(tType, "Repair", StringComparison.OrdinalIgnoreCase))
                {
                    grossRevenue += (totalPrice + laborFee);
                    laborRevenue += laborFee;
                    productCapitalCogs += (capital * qty);
                }
                else if (string.Equals(tType, "Return", StringComparison.OrdinalIgnoreCase))
                {
                    grossRevenue -= totalPrice;
                    productCapitalCogs -= (capital * qty);
                }
                else if (string.Equals(tType, "Damaged / Lost", StringComparison.OrdinalIgnoreCase))
                {
                    operationalLosses += (capital * qty);
                }
            }

            decimal grossProfit = grossRevenue - productCapitalCogs - operationalLosses;

            inventorycap.Text = "₱" + productCapitalCogs.ToString("N2");
            grossrev.Text = "₱" + grossRevenue.ToString("N2");
            laborrev.Text = "₱" + laborRevenue.ToString("N2");
            oploss.Text = "₱" + operationalLosses.ToString("N2");
            grossprof.Text = (grossProfit < 0 ? "-₱" + Math.Abs(grossProfit).ToString("N2") : "₱" + grossProfit.ToString("N2"));

            inventorycap.Refresh();
            grossrev.Refresh();
            laborrev.Refresh();
            oploss.Refresh();
            grossprof.Refresh();
        }


        //========================
        //DISPLAY LOGS TO LOGS GRID
        //========================
        private void LoadProductsToLogsGrid()
        {
            InitializeLogsSection();

            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\InventoryDB.mdf;Integrated Security=True";
            string query = @"SELECT 
                l.LogID, 
                l.UserID,
                p.Category, 
                p.SubCategory, 
                u.Username, 
                p.ProductID, 
                p.ProductName, 
                l.ActionType, 
                l.TransactionType,
                l.Quantity, 
                l.Capital,
                l.UnitPrice, 
                l.TotalPrice,
                l.LaborFee,
                l.GrandPrice,
                l.LogDate, 
                l.LogDescription, 
                l.BatchID, 
                CONVERT(VARCHAR(10), l.LogDate, 112) + '-' + LEFT(CAST(l.BatchID AS VARCHAR(50)), 5) AS BatchReference 
             FROM Logs l 
             INNER JOIN Products p ON l.ProductID = p.ProductID 
             INNER JOIN Users u ON l.UserID = u.UserID 
             ORDER BY l.LogDate DESC, l.BatchID, l.LogID ASC";
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    logsgrid.DataSource = dt;

                    bool canViewCostAndStatus = !IsRestrictedLogsRole();

                    string[] hiddenCols = { "LogDescription", "ProductID", "UserID", "Username", "Category", "SubCategory", "LogID", "BatchID" };
                    foreach (string colName in hiddenCols)
                    {
                        if (logsgrid.Columns[colName] != null)
                        {
                            logsgrid.Columns[colName].Visible = false;
                        }
                    }

                    if (logsgrid.Columns["BatchReference"] != null)
                    {
                        logsgrid.Columns["BatchReference"].HeaderText = "Batch Ref";
                        logsgrid.Columns["BatchReference"].DisplayIndex = 0;
                        logsgrid.Columns["BatchReference"].Width = 120;
                    }

                    logsgrid.Columns["ProductName"].HeaderText = "Product Name";
                    logsgrid.Columns["ActionType"].HeaderText = "Action";
                    logsgrid.Columns["TransactionType"].HeaderText = "Transaction";
                    logsgrid.Columns["Quantity"].HeaderText = "Qty";
                    logsgrid.Columns["Quantity"].Width = 65;

                    logsgrid.Columns["Capital"].HeaderText = "Capital";
                    logsgrid.Columns["Capital"].DefaultCellStyle.Format = "N2";
                    logsgrid.Columns["Capital"].Visible = canViewCostAndStatus;

                    logsgrid.Columns["UnitPrice"].HeaderText = "Unit Price";
                    logsgrid.Columns["UnitPrice"].DefaultCellStyle.Format = "N2";

                    logsgrid.Columns["TotalPrice"].HeaderText = "Total Price";
                    logsgrid.Columns["TotalPrice"].DefaultCellStyle.Format = "N2";

                    logsgrid.Columns["LaborFee"].HeaderText = "Labor Fee";
                    logsgrid.Columns["LaborFee"].DefaultCellStyle.Format = "N2";

                    logsgrid.Columns["GrandPrice"].HeaderText = "Grand Price";
                    logsgrid.Columns["GrandPrice"].DefaultCellStyle.Format = "N2";

                    logsgrid.Columns["LogDate"].HeaderText = "Date & Time";

                    ApplyLogsFilters();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading logs: " + ex.Message);
            }
        }


        //========================
        //LOGS GRID DOUBLE CLICK FUNCTION TO SEE FULL DETAILS
        //========================
        private void logsgrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = logsgrid.Rows[e.RowIndex];

                string batchRef = row.Cells["BatchReference"].Value.ToString();
                string productname = row.Cells["ProductName"].Value.ToString();
                string logId = row.Cells["LogID"].Value.ToString();
                string username = row.Cells["Username"].Value.ToString();
                string prod = row.Cells["ProductID"].Value.ToString();
                string action = row.Cells["ActionType"].Value.ToString();
                string qty = row.Cells["Quantity"].Value.ToString();
                string price = row.Cells["UnitPrice"].Value.ToString();
                string total = row.Cells["TotalPrice"].Value.ToString();
                string date = row.Cells["LogDate"].Value.ToString();
                string desc = row.Cells["LogDescription"].Value.ToString();

                LogsFullDetails details = new LogsFullDetails(batchRef, productname, logId, username, prod, action, qty, price, total, date, desc);
                details.ShowDialog();
            }
        }




        //========================
        //LOGS GRID DESIGN
        //========================
        private void SetupLogsGridStyle()
        {
            logsgrid.BackgroundColor = Color.White;
            logsgrid.BorderStyle = BorderStyle.None;
            logsgrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            logsgrid.RowHeadersVisible = false;
            logsgrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            logsgrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            logsgrid.MultiSelect = true;
            logsgrid.ReadOnly = true;
            logsgrid.AllowUserToAddRows = false;
            logsgrid.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            logsgrid.DefaultCellStyle.BackColor = Color.White;
            logsgrid.DefaultCellStyle.ForeColor = Color.Black;
            logsgrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(12, 17, 44);
            logsgrid.DefaultCellStyle.SelectionForeColor = Color.White;
            logsgrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            logsgrid.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            logsgrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            logsgrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            logsgrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.Black;
            logsgrid.EnableHeadersVisualStyles = false;
            logsgrid.RowTemplate.Height = 40;
        }


        //========================
        //LOGS REPAIR BUTTON FUNCTION
        //========================
        private void repairbtn_Click(object sender, EventArgs e)
        {
            if (!string.Equals(currentUserRole, "Mechanic", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "Only Mechanics are authorized to initiate a Repair Service (No Parts) transaction.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            // Block pure-labor mode if a floating Stock-in / Stock-out cart is already active
            if (_activeLogForm != null && !_activeLogForm.IsDisposed)
            {
                MessageBox.Show(
                    $"A {_activeLogForm.CurrentAction} window is already open. Please submit or cancel it before starting a Repair Service (No Parts) transaction.",
                    "Active Transaction in Progress",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                if (_activeLogForm.WindowState == FormWindowState.Minimized)
                    _activeLogForm.WindowState = FormWindowState.Normal;

                _activeLogForm.BringToFront();
                _activeLogForm.Activate();
                return;
            }

            string query = @"SELECT TOP 1 ProductID, ProductName, Stocks, Capital, Price 
                     FROM Products 
                     WHERE ProductName = @ProductName";

            DataTable serviceItem = DB.GetTable(query, new SqlParameter[]
            {
        new SqlParameter("@ProductName", "Repair Service (No Parts)")
            });

            if (serviceItem.Rows.Count == 0)
            {
                MessageBox.Show(
                    "The system item 'Repair Service (No Parts)' was not found in the Products table. Please run the database setup script first.",
                    "System Item Missing",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            // Modal ShowDialog(this) physically locks Dashboard.cs until submitted or canceled
            using (LogInfoForm pureRepairForm = new LogInfoForm(serviceItem, "Stock-out", isPureLaborRepair: true))
            {
                pureRepairForm.ShowDialog(this);
            }

            RefreshAllGridsAfterFormClose();
        }



        //========================
        //LOGS EXPORT BUTTON FUNCTION
        //========================
        private void exportbtn_Click(object sender, EventArgs e)
        {
            int displayedRowCount = logsgrid.Rows.Cast<DataGridViewRow>().Count(r => !r.IsNewRow);

            if (displayedRowCount == 0)
            {
                ExportNoSelect exportnoselect = new ExportNoSelect("There are no displayed logs to export.");
                exportnoselect.ShowDialog();
                return;
            }

            List<int> selectedLogIds = new List<int>();
            foreach (DataGridViewRow row in logsgrid.SelectedRows)
            {
                if (!row.IsNewRow && row.Cells["LogID"].Value != null && row.Cells["LogID"].Value != DBNull.Value)
                {
                    selectedLogIds.Add(Convert.ToInt32(row.Cells["LogID"].Value));
                }
            }

            ExportPrompt prompt = new ExportPrompt(
                "How would you like to export the logs?",
                hasSelection: selectedLogIds.Count > 0
            );
            prompt.ShowDialog();

            List<int> finalIdsToExport = new List<int>();

            if (prompt.UserChoice == "Selected")
            {
                finalIdsToExport = selectedLogIds;
            }
            else if (prompt.UserChoice == "Batch")
            {
                finalIdsToExport = GetFullBatchLogIds(selectedLogIds);
            }
            else if (prompt.UserChoice == "All")
            {
                foreach (DataGridViewRow row in logsgrid.Rows)
                {
                    if (!row.IsNewRow && row.Cells["LogID"].Value != null && row.Cells["LogID"].Value != DBNull.Value)
                    {
                        finalIdsToExport.Add(Convert.ToInt32(row.Cells["LogID"].Value));
                    }
                }
            }
            else
            {
                return;
            }

            if (finalIdsToExport.Count == 0)
                return;

            ExportForm exportForm = new ExportForm(finalIdsToExport);
            exportForm.ShowDialog();
        }






        //========================
        // Helper function to get all LogIDs in the same batches as the selected LogIDs
        //========================
        private List<int> GetFullBatchLogIds(List<int> selectedLogIds)
        {
            List<int> allLogIdsInBatches = new List<int>();
            string idList = string.Join(",", selectedLogIds);

            string query = $@"
        SELECT LogID FROM Logs 
        WHERE BatchID IN 
        ( SELECT BatchID FROM Logs WHERE LogID IN ({idList}) )";

            DataTable dt = DB.GetTable(query);
            foreach (DataRow row in dt.Rows)
            {
                allLogIdsInBatches.Add(Convert.ToInt32(row["LogID"]));
            }

            return allLogIdsInBatches;
        }

        //========================
        // FINANCIAL REPORT PDF GENERATOR (DATE-FILTERED VIA FROMDTP & TODTP)
        //========================
        private async void financialgenerate_Click(object sender, EventArgs e)
        {
            if (IsRestrictedLogsRole())
            {
                MessageBox.Show("You do not have permission to generate financial reports.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (logsgrid.DataSource == null || !(logsgrid.DataSource is DataTable sourceTable))
            {
                MessageBox.Show("No log data is loaded to generate a financial report.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DateTime? fromDate = fromdtp.Checked ? (DateTime?)fromdtp.Value.Date : null;
            DateTime? toDateInclusive = todtp.Checked ? (DateTime?)todtp.Value.Date : null;
            DateTime? toDateExclusive = toDateInclusive?.AddDays(1);

            if (fromDate.HasValue && toDateInclusive.HasValue && fromDate.Value > toDateInclusive.Value)
            {
                MessageBox.Show("The 'From' date cannot be later than the 'To' date.", "Invalid Date Range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Extract rows matching the fromdtp and todtp date range
            DataTable filteredLogs = sourceTable.Clone();
            foreach (DataRow row in sourceTable.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;

                DateTime logDate = Convert.ToDateTime(row["LogDate"]);
                if (fromDate.HasValue && logDate < fromDate.Value) continue;
                if (toDateExclusive.HasValue && logDate >= toDateExclusive.Value) continue;

                filteredLogs.ImportRow(row);
            }

            if (filteredLogs.Rows.Count == 0)
            {
                MessageBox.Show("There are no transactions recorded within the selected date range.", "Empty Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string periodLabel;
            if (fromDate.HasValue && toDateInclusive.HasValue)
                periodLabel = $"{fromDate.Value:MMMM dd, yyyy}  to  {toDateInclusive.Value:MMMM dd, yyyy}";
            else if (fromDate.HasValue)
                periodLabel = $"From {fromDate.Value:MMMM dd, yyyy} onwards";
            else if (toDateInclusive.HasValue)
                periodLabel = $"Up to {toDateInclusive.Value:MMMM dd, yyyy}";
            else
                periodLabel = "All-Time Records (All Dates)";

            string generatedBy = $"{GlobalVariables.storedusername} ({currentUserRole})";

            financialgenerate.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                string pdfPath = await Task.Run(() => BuildFinancialReportPdf(filteredLogs, periodLabel, generatedBy));

                if (!string.IsNullOrEmpty(pdfPath) && File.Exists(pdfPath))
                {
                    Process.Start(new ProcessStartInfo(pdfPath) { UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to generate Financial Report PDF: " + ex.Message, "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!this.IsDisposed)
                {
                    Cursor = Cursors.Default;
                    financialgenerate.Enabled = true;
                }
            }
        }

        private string GetReportsFolderPath()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            DirectoryInfo dir = new DirectoryInfo(baseDir);

            for (int i = 0; i < 3 && dir != null; i++)
            {
                if (dir.GetFiles("*.csproj").Length > 0)
                {
                    string projectReports = IOPath.Combine(dir.FullName, "Reports");
                    Directory.CreateDirectory(projectReports);
                    return projectReports;
                }
                dir = dir.Parent;
            }

            string appReports = IOPath.Combine(baseDir, "Reports");
            Directory.CreateDirectory(appReports);
            return appReports;
        }

        private decimal FetchCurrentOnHandInventoryCapital()
        {
            try
            {
                DataTable dt = DB.GetTable("SELECT ISNULL(SUM(Capital * Stocks), 0.00) FROM Products WHERE IsActive = 1");
                if (dt.Rows.Count > 0 && dt.Rows[0][0] != DBNull.Value)
                {
                    return Convert.ToDecimal(dt.Rows[0][0]);
                }
            }
            catch
            {
                // Fallback to 0.00
            }

            return 0.00m;
        }

        private string BuildFinancialReportPdf(DataTable filteredLogs, string periodLabel, string generatedBy)
        {
            string reportsFolder = GetReportsFolderPath();
            DateTime now = DateTime.Now;
            string fileName = $"Financial_Report_{now:yyyyMMdd_HHmmss}.pdf";
            string pdfPath = IOPath.Combine(reportsFolder, fileName);

            // Aggregate period totals
            decimal grossRevenue = 0m;
            decimal laborRevenue = 0m;
            decimal productCapitalCogs = 0m;
            decimal operationalLosses = 0m;
            decimal replenishedCapital = 0m;

            string[] trackedTypes = { "Retail Checkout", "Repair", "Return", "Replenish", "Damaged / Lost" };
            Dictionary<string, int> typeLineCount = trackedTypes.ToDictionary(t => t, t => 0);
            Dictionary<string, int> typeUnitCount = trackedTypes.ToDictionary(t => t, t => 0);
            Dictionary<string, decimal> typeCapitalSum = trackedTypes.ToDictionary(t => t, t => 0m);
            Dictionary<string, decimal> typeLaborSum = trackedTypes.ToDictionary(t => t, t => 0m);
            Dictionary<string, decimal> typeTotalSum = trackedTypes.ToDictionary(t => t, t => 0m);

            foreach (DataRow row in filteredLogs.Rows)
            {
                string tType = row["TransactionType"]?.ToString() ?? string.Empty;
                int qty = row["Quantity"] != DBNull.Value ? Convert.ToInt32(row["Quantity"]) : 0;
                decimal capital = row["Capital"] != DBNull.Value ? Convert.ToDecimal(row["Capital"]) : 0m;
                decimal laborFee = row["LaborFee"] != DBNull.Value ? Convert.ToDecimal(row["LaborFee"]) : 0m;
                decimal totalPrice = row["TotalPrice"] != DBNull.Value ? Convert.ToDecimal(row["TotalPrice"]) : 0m;
                decimal lineCapital = capital * qty;

                if (typeLineCount.ContainsKey(tType))
                {
                    typeLineCount[tType]++;
                    typeUnitCount[tType] += qty;
                    typeCapitalSum[tType] += lineCapital;
                    typeLaborSum[tType] += laborFee;
                    typeTotalSum[tType] += (totalPrice + laborFee);
                }

                if (string.Equals(tType, "Retail Checkout", StringComparison.OrdinalIgnoreCase))
                {
                    grossRevenue += totalPrice;
                    productCapitalCogs += lineCapital;
                }
                else if (string.Equals(tType, "Repair", StringComparison.OrdinalIgnoreCase))
                {
                    grossRevenue += (totalPrice + laborFee);
                    laborRevenue += laborFee;
                    productCapitalCogs += lineCapital;
                }
                else if (string.Equals(tType, "Return", StringComparison.OrdinalIgnoreCase))
                {
                    grossRevenue -= totalPrice;
                    productCapitalCogs -= lineCapital;
                }
                else if (string.Equals(tType, "Damaged / Lost", StringComparison.OrdinalIgnoreCase))
                {
                    operationalLosses += lineCapital;
                }
                else if (string.Equals(tType, "Replenish", StringComparison.OrdinalIgnoreCase))
                {
                    replenishedCapital += lineCapital;
                }
            }

            decimal grossProfit = grossRevenue - productCapitalCogs - operationalLosses;
            decimal currentOnHandCapital = FetchCurrentOnHandInventoryCapital();

            DeviceRgb navyColor = new DeviceRgb(12, 17, 44);
            DeviceRgb softFill = new DeviceRgb(245, 247, 250);
            DeviceRgb accentTint = new DeviceRgb(234, 239, 248);
            DeviceRgb borderGray = new DeviceRgb(210, 215, 224);

            PdfFont regularFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            PdfFont boldFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);

            using (PdfWriter writer = new PdfWriter(pdfPath))
            using (PdfDocument pdfDoc = new PdfDocument(writer))
            using (Document document = new Document(pdfDoc, PageSize.A4))
            {
                document.SetMargins(28, 28, 28, 28);

                // 1. Header Banner
                Table headerTable = new Table(UnitValue.CreatePercentArray(new float[] { 62f, 38f }))
                    .UseAllAvailableWidth()
                    .SetMarginBottom(14);

                Cell leftHeader = new Cell()
                    .SetBackgroundColor(navyColor)
                    .SetBorder(Border.NO_BORDER)
                    .SetPadding(14);
                leftHeader.Add(new Paragraph("ALVIN'S BIKE REPAIR SHOP")
                    .SetFont(boldFont)
                    .SetFontSize(15)
                    .SetFontColor(ColorConstants.WHITE)
                    .SetMarginBottom(2));
                leftHeader.Add(new Paragraph("50 E. Abello, Marikina City, Metro Manila")
                    .SetFont(regularFont)
                    .SetFontSize(9)
                    .SetFontColor(new DeviceRgb(210, 218, 232))
                    .SetMarginBottom(0));

                Cell rightHeader = new Cell()
                    .SetBackgroundColor(navyColor)
                    .SetBorder(Border.NO_BORDER)
                    .SetPadding(14)
                    .SetTextAlignment(TextAlignment.RIGHT)
                    .SetVerticalAlignment(VerticalAlignment.MIDDLE);
                rightHeader.Add(new Paragraph("POS FINANCIAL REPORT")
                    .SetFont(boldFont)
                    .SetFontSize(12)
                    .SetFontColor(ColorConstants.WHITE)
                    .SetMarginBottom(2));
                rightHeader.Add(new Paragraph($"Generated: {now:yyyy-MM-dd hh:mm tt}")
                    .SetFont(regularFont)
                    .SetFontSize(8.5f)
                    .SetFontColor(new DeviceRgb(210, 218, 232))
                    .SetMarginBottom(0));

                headerTable.AddCell(leftHeader);
                headerTable.AddCell(rightHeader);
                document.Add(headerTable);

                // 2. Report Scope & Metadata
                Table metaTable = new Table(UnitValue.CreatePercentArray(new float[] { 55f, 45f }))
                    .UseAllAvailableWidth()
                    .SetMarginBottom(14);

                Cell metaLeft = new Cell()
                    .SetBackgroundColor(softFill)
                    .SetBorder(new SolidBorder(borderGray, 0.75f))
                    .SetPadding(10);
                metaLeft.Add(CreatePdfMetaLine("Covered Period:", periodLabel, boldFont, regularFont, navyColor));
                metaLeft.Add(CreatePdfMetaLine("Total Records Included:", $"{filteredLogs.Rows.Count} log entries", boldFont, regularFont, navyColor));

                Cell metaRight = new Cell()
                    .SetBackgroundColor(softFill)
                    .SetBorder(new SolidBorder(borderGray, 0.75f))
                    .SetPadding(10);
                metaRight.Add(CreatePdfMetaLine("Prepared By:", generatedBy, boldFont, regularFont, navyColor));
                metaRight.Add(CreatePdfMetaLine("Currency:", "Philippine Peso (PHP)", boldFont, regularFont, navyColor));

                metaTable.AddCell(metaLeft);
                metaTable.AddCell(metaRight);
                document.Add(metaTable);

                // 3. Executive Financial Analytics Summary
                document.Add(new Paragraph("I. EXECUTIVE FINANCIAL ANALYTICS SUMMARY")
                    .SetFont(boldFont)
                    .SetFontSize(10)
                    .SetFontColor(navyColor)
                    .SetMarginBottom(6));

                Table summaryGrid = new Table(UnitValue.CreatePercentArray(new float[] { 34f, 16f, 34f, 16f }))
                    .UseAllAvailableWidth()
                    .SetMarginBottom(16);

                AddPdfMetricPair(summaryGrid, "Period Gross Revenue", $"PHP {grossRevenue:N2}", "Period Product Capital (COGS)", $"PHP {productCapitalCogs:N2}", regularFont, boldFont, navyColor, borderGray, false);
                AddPdfMetricPair(summaryGrid, "Period Labor Revenue", $"PHP {laborRevenue:N2}", "Period Operational Losses", $"PHP {operationalLosses:N2}", regularFont, boldFont, navyColor, borderGray, false);
                AddPdfMetricPair(summaryGrid, "Period Gross Profit", FormatSignedPhp(grossProfit), "On-Hand Inventory Capital", $"PHP {currentOnHandCapital:N2}", boldFont, boldFont, navyColor, borderGray, true);

                document.Add(summaryGrid);

                // 4. Breakdown by Transaction Type
                document.Add(new Paragraph("II. BREAKDOWN BY TRANSACTION TYPE")
                    .SetFont(boldFont)
                    .SetFontSize(10)
                    .SetFontColor(navyColor)
                    .SetMarginBottom(6));

                Table breakdownTable = new Table(UnitValue.CreatePercentArray(new float[] { 28f, 12f, 12f, 16f, 16f, 16f }))
                    .UseAllAvailableWidth()
                    .SetMarginBottom(16);

                string[] bHeaders = { "TRANSACTION TYPE", "ENTRIES", "UNITS", "CAPITAL COST", "LABOR FEE", "BILLED / REFUND" };
                TextAlignment[] bAlign = { TextAlignment.LEFT, TextAlignment.CENTER, TextAlignment.CENTER, TextAlignment.RIGHT, TextAlignment.RIGHT, TextAlignment.RIGHT };

                for (int i = 0; i < bHeaders.Length; i++)
                {
                    breakdownTable.AddHeaderCell(CreatePdfHeaderCell(bHeaders[i], boldFont, navyColor, bAlign[i]));
                }

                string[] displayOrder = { "Retail Checkout", "Repair", "Return", "Replenish", "Damaged / Lost" };
                for (int i = 0; i < displayOrder.Length; i++)
                {
                    string key = displayOrder[i];
                    string displayLabel = key == "Return" ? "Customer Returns" : (key == "Replenish" ? "Replenish Stocks" : key);
                    DeviceRgb rowBg = (i % 2 == 1) ? softFill : new DeviceRgb(255, 255, 255);

                    breakdownTable.AddCell(CreatePdfBodyCell(displayLabel, boldFont, rowBg, borderGray, TextAlignment.LEFT));
                    breakdownTable.AddCell(CreatePdfBodyCell(typeLineCount[key].ToString(), regularFont, rowBg, borderGray, TextAlignment.CENTER));
                    breakdownTable.AddCell(CreatePdfBodyCell(typeUnitCount[key].ToString(), regularFont, rowBg, borderGray, TextAlignment.CENTER));
                    breakdownTable.AddCell(CreatePdfBodyCell($"PHP {typeCapitalSum[key]:N2}", regularFont, rowBg, borderGray, TextAlignment.RIGHT));
                    breakdownTable.AddCell(CreatePdfBodyCell($"PHP {typeLaborSum[key]:N2}", regularFont, rowBg, borderGray, TextAlignment.RIGHT));
                    breakdownTable.AddCell(CreatePdfBodyCell($"PHP {typeTotalSum[key]:N2}", boldFont, rowBg, borderGray, TextAlignment.RIGHT));
                }

                document.Add(breakdownTable);

                // 5. Itemized Transaction Ledger
                document.Add(new Paragraph("III. ITEMIZED TRANSACTION LEDGER")
                    .SetFont(boldFont)
                    .SetFontSize(10)
                    .SetFontColor(navyColor)
                    .SetMarginBottom(6));

                Table ledgerTable = new Table(UnitValue.CreatePercentArray(new float[] { 13f, 12f, 21f, 12f, 5f, 9f, 9f, 9f, 10f }))
                    .UseAllAvailableWidth()
                    .SetMarginBottom(16);

                string[] lHeaders = { "DATE & TIME", "BATCH REF", "PRODUCT", "TYPE", "QTY", "CAPITAL", "LABOR", "TOTAL", "GRAND" };
                TextAlignment[] lAlign =
                {
            TextAlignment.LEFT,
            TextAlignment.LEFT,
            TextAlignment.LEFT,
            TextAlignment.LEFT,
            TextAlignment.CENTER,
            TextAlignment.RIGHT,
            TextAlignment.RIGHT,
            TextAlignment.RIGHT,
            TextAlignment.RIGHT
        };

                for (int i = 0; i < lHeaders.Length; i++)
                {
                    ledgerTable.AddHeaderCell(CreatePdfHeaderCell(lHeaders[i], boldFont, navyColor, lAlign[i], 7f));
                }

                // Order chronologically while keeping multi-item batches grouped with Row 1 on top
                DataRow[] orderedRows = filteredLogs.Select("", "LogDate ASC, BatchID ASC, LogID ASC");
                for (int i = 0; i < orderedRows.Length; i++)
                {
                    DataRow r = orderedRows[i];
                    DeviceRgb rowBg = (i % 2 == 1) ? softFill : new DeviceRgb(255, 255, 255);

                    DateTime dtVal = Convert.ToDateTime(r["LogDate"]);
                    string batchRef = r["BatchReference"]?.ToString() ?? "";
                    string prodName = r["ProductName"]?.ToString() ?? "";
                    string tType = r["TransactionType"]?.ToString() ?? "";
                    int qty = r["Quantity"] != DBNull.Value ? Convert.ToInt32(r["Quantity"]) : 0;
                    decimal lineCap = (r["Capital"] != DBNull.Value ? Convert.ToDecimal(r["Capital"]) : 0m) * qty;
                    decimal labor = r["LaborFee"] != DBNull.Value ? Convert.ToDecimal(r["LaborFee"]) : 0m;
                    decimal total = r["TotalPrice"] != DBNull.Value ? Convert.ToDecimal(r["TotalPrice"]) : 0m;
                    decimal grand = r["GrandPrice"] != DBNull.Value ? Convert.ToDecimal(r["GrandPrice"]) : 0m;

                    ledgerTable.AddCell(CreatePdfBodyCell(dtVal.ToString("MM/dd/yy hh:mm tt"), regularFont, rowBg, borderGray, TextAlignment.LEFT, 7f));
                    ledgerTable.AddCell(CreatePdfBodyCell(batchRef, regularFont, rowBg, borderGray, TextAlignment.LEFT, 7f));
                    ledgerTable.AddCell(CreatePdfBodyCell(prodName, boldFont, rowBg, borderGray, TextAlignment.LEFT, 7f));
                    ledgerTable.AddCell(CreatePdfBodyCell(tType, regularFont, rowBg, borderGray, TextAlignment.LEFT, 7f));
                    ledgerTable.AddCell(CreatePdfBodyCell(qty.ToString(), regularFont, rowBg, borderGray, TextAlignment.CENTER, 7f));
                    ledgerTable.AddCell(CreatePdfBodyCell($"{lineCap:N2}", regularFont, rowBg, borderGray, TextAlignment.RIGHT, 7f));
                    ledgerTable.AddCell(CreatePdfBodyCell($"{labor:N2}", regularFont, rowBg, borderGray, TextAlignment.RIGHT, 7f));
                    ledgerTable.AddCell(CreatePdfBodyCell($"{total:N2}", regularFont, rowBg, borderGray, TextAlignment.RIGHT, 7f));
                    ledgerTable.AddCell(CreatePdfBodyCell($"{grand:N2}", boldFont, rowBg, borderGray, TextAlignment.RIGHT, 7f));
                }

                document.Add(ledgerTable);

                // 6. Footer Note
                document.Add(new Paragraph($"Replenished Stock Capital in Period: PHP {replenishedCapital:N2}  |  System-Generated POS Financial Audit Report")
                    .SetFont(regularFont)
                    .SetFontSize(8)
                    .SetFontColor(new DeviceRgb(95, 102, 114))
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetPaddingTop(8)
                    .SetBorderTop(new SolidBorder(borderGray, 0.75f)));
            }

            return pdfPath;
        }

        private string FormatSignedPhp(decimal amount)
        {
            return amount < 0 ? "-PHP " + Math.Abs(amount).ToString("N2") : "PHP " + amount.ToString("N2");
        }

        private Paragraph CreatePdfMetaLine(string label, string value, PdfFont boldFont, PdfFont regularFont, DeviceRgb navyColor)
        {
            Paragraph p = new Paragraph().SetFontSize(8.5f).SetMarginBottom(3);
            p.Add(new Text(label + " ").SetFont(boldFont).SetFontColor(navyColor));
            p.Add(new Text(value).SetFont(regularFont).SetFontColor(ColorConstants.BLACK));
            return p;
        }

        private void AddPdfMetricPair(
            Table table,
            string label1, string val1,
            string label2, string val2,
            PdfFont labelFont, PdfFont valFont,
            DeviceRgb navyColor, DeviceRgb borderGray,
            bool highlightRow)
        {
            DeviceRgb bg = highlightRow ? navyColor : new DeviceRgb(255, 255, 255);
            iText.Kernel.Colors.Color fg = highlightRow ? ColorConstants.WHITE : ColorConstants.BLACK;
            iText.Kernel.Colors.Color lblColor = highlightRow ? ColorConstants.WHITE : navyColor;

            table.AddCell(new Cell().SetBackgroundColor(bg).SetBorder(new SolidBorder(borderGray, 0.5f)).SetPadding(8)
                .Add(new Paragraph(label1).SetFont(labelFont).SetFontSize(8.5f).SetFontColor(lblColor).SetMarginBottom(0)));
            table.AddCell(new Cell().SetBackgroundColor(bg).SetBorder(new SolidBorder(borderGray, 0.5f)).SetPadding(8).SetTextAlignment(TextAlignment.RIGHT)
                .Add(new Paragraph(val1).SetFont(valFont).SetFontSize(9f).SetFontColor(fg).SetMarginBottom(0)));

            table.AddCell(new Cell().SetBackgroundColor(bg).SetBorder(new SolidBorder(borderGray, 0.5f)).SetPadding(8)
                .Add(new Paragraph(label2).SetFont(labelFont).SetFontSize(8.5f).SetFontColor(lblColor).SetMarginBottom(0)));
            table.AddCell(new Cell().SetBackgroundColor(bg).SetBorder(new SolidBorder(borderGray, 0.5f)).SetPadding(8).SetTextAlignment(TextAlignment.RIGHT)
                .Add(new Paragraph(val2).SetFont(valFont).SetFontSize(9f).SetFontColor(fg).SetMarginBottom(0)));
        }

        private Cell CreatePdfHeaderCell(string text, PdfFont boldFont, DeviceRgb navyColor, TextAlignment align, float fontSize = 8f)
        {
            return new Cell()
                .SetBackgroundColor(navyColor)
                .SetBorder(new SolidBorder(navyColor, 0.5f))
                .SetPadding(6)
                .SetTextAlignment(align)
                .Add(new Paragraph(text).SetFont(boldFont).SetFontSize(fontSize).SetFontColor(ColorConstants.WHITE).SetMarginBottom(0));
        }

        private Cell CreatePdfBodyCell(string text, PdfFont font, DeviceRgb bg, DeviceRgb borderGray, TextAlignment align, float fontSize = 8f)
        {
            return new Cell()
                .SetBackgroundColor(bg)
                .SetBorder(new SolidBorder(borderGray, 0.5f))
                .SetPadding(5)
                .SetTextAlignment(align)
                .Add(new Paragraph(text).SetFont(font).SetFontSize(fontSize).SetMarginBottom(0));
        }














        //------------------------------------------- ACCOUNTS SECTION -----------------------------------------------------
        private void accountsbtn_Click(object sender, EventArgs e)
        {
            SetActiveButton(accountsbtn);
            ShowPanel(accountscont);
            LoadAccsToAllAccsGrid();
            SetupAllAccsGridStyle();

        }





        //========================
        //ACCOUNTS GRID DESIGN
        //========================


        private void LoadAccsToAllAccsGrid()
        {
            if (!currentUserRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                allaccsgrid.DataSource = null;
                return;
            }

            try
            {
                string query = @"SELECT 
                    UserID, 
                    Username, 
                    Role, 
                    CASE 
                        WHEN IsActive = 1 THEN 'Active'
                        ELSE 'Deactivated'
                    END AS IsActive
                 FROM Users 
                 WHERE UserID <> @CurrentUserID";

                SqlParameter[] parameters = new SqlParameter[]
                {
            new SqlParameter("@CurrentUserID", GlobalVariables.storeduserid)
                };

                DataTable dt = DB.GetTable(query, parameters);
                allaccsgrid.DataSource = dt;

                if (allaccsgrid.Columns.Count > 0)
                {
                    allaccsgrid.Columns["UserID"].HeaderText = "ID";
                    allaccsgrid.Columns["UserID"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    allaccsgrid.Columns["UserID"].Width = 40;

                    allaccsgrid.Columns["Username"].HeaderText = "Username";
                    allaccsgrid.Columns["Role"].HeaderText = "Role";
                    allaccsgrid.Columns["IsActive"].HeaderText = "Account Status";

                    UpdateChangeAccButtonText();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading accounts: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void SetupAllAccsGridStyle()
        {
            
            allaccsgrid.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            allaccsgrid.DefaultCellStyle.BackColor = Color.White;
            allaccsgrid.DefaultCellStyle.ForeColor = Color.Black;
            allaccsgrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(12, 17, 44);
            allaccsgrid.DefaultCellStyle.SelectionForeColor = Color.White;
            

            allaccsgrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            allaccsgrid.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            allaccsgrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            allaccsgrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            allaccsgrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.Black;
         
            allaccsgrid.EnableHeadersVisualStyles = false;
            allaccsgrid.RowTemplate.Height = 40;
        }







        //============================
        //ACCOUNTS ADD, EDIT, ACTIVATE/DEACTIVATE, RESET 2FA BUTTON FUNCTION
        //============================
        private void editaccbtn_Click(object sender, EventArgs e)
        {
           
            if (allaccsgrid.SelectedRows.Count == 0)
            {
                EditAccNoSelect editnoselect = new EditAccNoSelect();
                editnoselect.ShowDialog();
                return;
            }

            
            DataGridViewRow row = allaccsgrid.SelectedRows[0];

            int userId = Convert.ToInt32(row.Cells["UserID"].Value);
            string username = row.Cells["Username"].Value.ToString();
            string role = row.Cells["Role"].Value.ToString();

           
            EditAcc editForm = new EditAcc(userId, username, role);
            editForm.ShowDialog();
            RefreshAllGridsAfterFormClose();
            
        }

        private void addaccbtn_Click(object sender, EventArgs e)
        {
            AddAcc addAccForm = new AddAcc();
            addAccForm.ShowDialog();
            RefreshAllGridsAfterFormClose();
        }

        private void allaccsgrid_SelectionChanged(object sender, EventArgs e)
        {
            UpdateChangeAccButtonText();
            changeacc.Refresh();
        }

        private void UpdateChangeAccButtonText()
        {
            if (allaccsgrid.SelectedRows.Count == 0)
            {
                changeacc.Text = "Deactivate";
                return;
            }

            DataGridViewRow row = allaccsgrid.SelectedRows[0];
            string status = row.Cells["IsActive"].Value?.ToString();
            bool isActive = string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase);

            changeacc.Text = isActive ? "Deactivate" : "Activate";

            changeacc.Refresh();
        }

        private void changeacc_Click(object sender, EventArgs e)
        {
            if (allaccsgrid.SelectedRows.Count == 0)
            {
                EditAccNoSelect editnoselect = new EditAccNoSelect();
                editnoselect.ShowDialog();
                return;
            }

            DataGridViewRow row = allaccsgrid.SelectedRows[0];
            int userId = Convert.ToInt32(row.Cells["UserID"].Value);
            string username = row.Cells["Username"].Value?.ToString();
            string role = row.Cells["Role"].Value?.ToString();
            string status = row.Cells["IsActive"].Value?.ToString();
            bool isActive = string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase);

            bool isTargetBackupAdmin = string.Equals(username, "admin-backup", StringComparison.OrdinalIgnoreCase);
            bool isCurrentBackupAdmin = string.Equals(GlobalVariables.storedusername, "admin-backup", StringComparison.OrdinalIgnoreCase);
            bool isTargetAdmin = string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase);

            
            if (isActive)
            {
                if (isTargetBackupAdmin)
                {
                    
                    CannotDeactAdmin cannotdeactadmin = new CannotDeactAdmin();
                    cannotdeactadmin.ShowDialog(); 
                    return;
                }

                if (isCurrentBackupAdmin && isTargetAdmin)
                {
                    CannotDeactAdmin cannotdeactadmin = new CannotDeactAdmin();
                    cannotdeactadmin.ShowDialog();
                    return;
                }
            }

            bool newStatus = !isActive;
            string actionText = isActive ? "deactivate" : "activate";
            string titleText = isActive ? "Confirm Deactivation" : "Confirm Activation";

            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to {actionText} the account \"{username}\"?",
                titleText,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                string query = "UPDATE Users SET IsActive = @IsActive WHERE UserID = @UserID";
                SqlParameter[] parameters = new SqlParameter[]
                {
            new SqlParameter("@IsActive", newStatus),
            new SqlParameter("@UserID", userId)
                };

                bool success = DB.ExecuteTransaction(
                    new string[] { query },
                    new SqlParameter[][] { parameters }
                );

                if (success)
                {
                    MessageBox.Show(
                        $"Account \"{username}\" has been {(newStatus ? "activated" : "deactivated")}.",
                        "Account Status Updated",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    RefreshAllGridsAfterFormClose();
                }
                else
                {
                    MessageBox.Show(
                        "Failed to update account status. The transaction was rolled back.",
                        "Update Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating account status: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void resetbtn_Click(object sender, EventArgs e)
        {
            if (allaccsgrid.SelectedRows.Count == 0)
            {
                EditAccNoSelect editnoselect = new EditAccNoSelect();
                editnoselect.ShowDialog();
                return;
            }

            DataGridViewRow row = allaccsgrid.SelectedRows[0];
            int userId = Convert.ToInt32(row.Cells["UserID"].Value);
            string username = row.Cells["Username"].Value?.ToString();

            try
            {
          
                string checkQuery = "SELECT IsTwoFactorEnabled FROM Users WHERE UserID = @UserID";
                DataTable dt = DB.GetTable(checkQuery, new SqlParameter[]
                {
            new SqlParameter("@UserID", userId)
                });

                bool has2FA = dt.Rows.Count > 0 &&
                              dt.Rows[0]["IsTwoFactorEnabled"] != DBNull.Value &&
                              Convert.ToBoolean(dt.Rows[0]["IsTwoFactorEnabled"]);

                if (!has2FA)
                {
                    MessageBox.Show(
                        $"Two-Factor Authentication is not currently enabled for \"{username}\".",
                        "2FA Not Enabled",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    $"Are you sure you want to reset Two-Factor Authentication for \"{username}\"?\n\nThey will be able to log in using only their password until they set up 2FA again.",
                    "Confirm 2FA Reset",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (confirm != DialogResult.Yes)
                    return;

                string resetQuery = "UPDATE Users SET IsTwoFactorEnabled = 0, TwoFactorSecret = NULL WHERE UserID = @UserID";
                SqlParameter[] resetParams = new SqlParameter[]
                {
            new SqlParameter("@UserID", userId)
                };

                bool success = DB.ExecuteTransaction(
                    new string[] { resetQuery },
                    new SqlParameter[][] { resetParams }
                );

                if (success)
                {
                    MessageBox.Show(
                        $"Two-Factor Authentication has been reset for \"{username}\".",
                        "2FA Reset Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    RefreshAllGridsAfterFormClose();
                }
                else
                {
                    MessageBox.Show(
                        "Failed to reset 2FA. The transaction was rolled back.",
                        "Reset Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error resetting 2FA: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //---------------------------------------------- LOGOUT FUNCTION -----------------------------------------------------

        private void logoutbtn_Click(object sender, EventArgs e)
        {
            using (LogoutConfirm logout = new LogoutConfirm())
            {
                if (logout.ShowDialog() == DialogResult.Yes)
                {
                    GlobalVariables.storedusername = null;

                    login Login = new login();
                    Login.Show();
                    this.Hide();
                }
            }
        }

        private void ApplyProductGridRoleVisibility(DataGridView grid)
        {
            bool canViewCostAndStatus = !IsRestrictedLogsRole();
            bool isMechanic = string.Equals(currentUserRole, "Mechanic", StringComparison.OrdinalIgnoreCase);
            repairbtn.Visible = isMechanic;

            if (grid.Columns.Contains("Capital"))
            {
                grid.Columns["Capital"].HeaderText = "Capital (PHP)";
                grid.Columns["Capital"].DefaultCellStyle.Format = "N2";
                grid.Columns["Capital"].Visible = canViewCostAndStatus;
            }

            if (grid.Columns.Contains("Status"))
            {
                grid.Columns["Status"].HeaderText = "Status";
                grid.Columns["Status"].Visible = canViewCostAndStatus;
            }
        }








        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void foxBigLabel1_Click(object sender, EventArgs e)
        {

        }

        private void home_btn_Click(object sender, EventArgs e)
        {

        }

        private void crownButton1_Click(object sender, EventArgs e)
        {

        }

        private void logscont_Paint(object sender, PaintEventArgs e)
        {

        }

        private void admintext_Click(object sender, EventArgs e)
        {

        }

        private void foxBigLabel2_Click(object sender, EventArgs e)
        {

        }

        private void foxBigLabel2_Click_1(object sender, EventArgs e)
        {

        }

        private void foxBigLabel7_Click(object sender, EventArgs e)
        {

        }

        
        

        

       

        private void productlistnum_Click(object sender, EventArgs e)
        {

        }

        private void logsgrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void searchbarpic_Click(object sender, EventArgs e)
        {

        }

        private void sidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        
    }
}
