using ReaLTaiizor.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

            clearbtn.Visible = false;

            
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
                addproductsbtn.Visible = false;
                accountsbtn.Visible = false;
                accountscont.Visible = false;
            }
            else if (role == "staff")
            {

                addproductsbtn.Visible = false;
                accountsbtn.Visible = false;
                accountscont.Visible = false;

                lowcont.Visible = false;
                nocont.Visible = false;

                lowbtn.Visible = false;
                nobtn.Visible = false;

                editproductbtn.Visible = false;
                deactproduct.Visible = false;
            }

            else if (role == "mechanic")
            {
                addproductsbtn.Visible = false;
                accountsbtn.Visible = false;
                accountscont.Visible = false;

                lowcont.Visible = false;
                nocont.Visible = false;

                lowbtn.Visible = false;
                nobtn.Visible = false;

                logsbtn.Visible = false;
                logscont.Visible = false;

                editproductbtn.Visible = false;
                deactproduct.Visible = false;

                searchbtn.Visible = false;
                searchcont.Visible = false;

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

            ProductsGrid.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            ProductsGrid.DefaultCellStyle.BackColor = Color.White;
            ProductsGrid.DefaultCellStyle.ForeColor = Color.Black;
            ProductsGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(12, 17, 44);
            ProductsGrid.DefaultCellStyle.SelectionForeColor = Color.White;

            ProductsGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 13, FontStyle.Bold);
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
                     FROM Products";

            if (!isAdmin)
            {
                query += " WHERE IsActive = 1";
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
        private void UpdateDashboardStats()
        {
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
            ISNULL(SUM(CASE WHEN TransactionType IN ('Retail Checkout', 'Repair') THEN TotalPrice ELSE 0.00 END), 0.00)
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

                        // Force ReaLTaiizor label repaints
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
        //SEARCH BUTTON
        //========================
        private void searchbtn_Click(object sender, EventArgs e)
        {
            SetActiveButton(searchbtn);
            ShowPanel(searchcont);
            SetupSearchGridStyle();
            LoadProductsToSearchGrid();
        }

        //========================
        // SEARCHBAR FUNCTION
        //========================

        private void searchbartxtbox_TextChanged(object sender, EventArgs e)
        {
            LoadProductsToSearchGrid();
        }


        //========================
        //SEARCH CATEGORY DROPDOWN FUNCTION
        //========================
        private void categorydrop_SelectedIndexChanged(object sender, EventArgs e)
        {
            subcategorydrop.Items.Clear();
            subcategorydrop.Items.Add("All");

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

                case "All":
                    
                    break;
            }

            subcategorydrop.SelectedIndex = 0; 
        }

        //=======================
        //FILTER SEARCH RESULT BUTTON
        //=======================
        
        private void foxButton1_Click(object sender, EventArgs e)
        {
            LoadProductsToSearchGrid();
        }



        private void LoadProductsToSearchGrid()
        {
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
             WHERE 1 = 1";

            if (!isAdmin)
            {
                query += " AND IsActive = 1";
            }

            List<SqlParameter> parameters = new List<SqlParameter>();

            if (!string.IsNullOrEmpty(categorydrop.Text) && categorydrop.Text != "All")
            {
                query += " AND Category = @Category";
                parameters.Add(new SqlParameter("@Category", categorydrop.Text));
            }

            if (!string.IsNullOrEmpty(subcategorydrop.Text) && subcategorydrop.Text != "All")
            {
                query += " AND SubCategory = @SubCategory";
                parameters.Add(new SqlParameter("@SubCategory", subcategorydrop.Text));
            }

            string searchKeyword = searchbartxtbox.Text.Trim();
            if (!string.IsNullOrEmpty(searchKeyword))
            {
                query += " AND (ProductName LIKE @Search OR CAST(ProductID AS VARCHAR(20)) LIKE @Search)";
                parameters.Add(new SqlParameter("@Search", "%" + searchKeyword + "%"));
            }

            searchresultgrid.DataSource = DB.GetTable(query, parameters.ToArray());

            searchresultgrid.Columns["ProductID"].HeaderText = "ID";
            searchresultgrid.Columns["ProductID"].Width = 40;
            searchresultgrid.Columns["ProductName"].HeaderText = "Product Name";
            searchresultgrid.Columns["Category"].HeaderText = "Category";
            searchresultgrid.Columns["SubCategory"].HeaderText = "Sub-Category";
            searchresultgrid.Columns["Capital"].HeaderText = "Capital (PHP)";
            searchresultgrid.Columns["Capital"].DefaultCellStyle.Format = "N2";
            searchresultgrid.Columns["Price"].HeaderText = "Price (PHP)";
            searchresultgrid.Columns["Price"].DefaultCellStyle.Format = "N2";
            searchresultgrid.Columns["Stocks"].HeaderText = "Stock Level";
            searchresultgrid.Columns["ImagePath"].Visible = false;

            searchresultgrid.Columns["Status"].HeaderText = "Status";
            searchresultgrid.Columns["Status"].Visible = isAdmin;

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

            searchresultgrid.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            searchresultgrid.DefaultCellStyle.BackColor = Color.White;
            searchresultgrid.DefaultCellStyle.ForeColor = Color.Black;
            searchresultgrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(12, 17, 44);
            searchresultgrid.DefaultCellStyle.SelectionForeColor = Color.White;

            searchresultgrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 13, FontStyle.Bold);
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
        private void LoadProductsToLowStockGrid()
        {
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\InventoryDB.mdf;Integrated Security=True";
            string query = "SELECT ProductID, ProductName, Category, SubCategory, Capital, Price, Stocks, CASE WHEN IsActive = 1 THEN 'Active' ELSE 'Deactivated' END AS Status FROM Products WHERE 1 = 1 AND Stocks > 0 AND Stocks < 3";
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    lowstockgrid.DataSource = dt;
                    lowstockgrid.Columns["ProductID"].HeaderText = "ID";
                    lowstockgrid.Columns["ProductID"].Width = 40;
                    lowstockgrid.Columns["ProductName"].HeaderText = "Product Name";
                    lowstockgrid.Columns["Category"].HeaderText = "Category";
                    lowstockgrid.Columns["SubCategory"].HeaderText = "Sub-Category";
                    lowstockgrid.Columns["Capital"].HeaderText = "Capital (PHP)";
                    lowstockgrid.Columns["Capital"].DefaultCellStyle.Format = "N2";
                    lowstockgrid.Columns["Price"].HeaderText = "Price (PHP)";
                    lowstockgrid.Columns["Price"].DefaultCellStyle.Format = "N2";
                    lowstockgrid.Columns["Stocks"].HeaderText = "Stock Level";
                    lowstockgrid.Columns["Status"].HeaderText = "Status";
                }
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
 
            lowstockgrid.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            lowstockgrid.DefaultCellStyle.BackColor = Color.White;
            lowstockgrid.DefaultCellStyle.ForeColor = Color.Black;
            lowstockgrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(12, 17, 44);
            lowstockgrid.DefaultCellStyle.SelectionForeColor = Color.White;

            lowstockgrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 13, FontStyle.Bold);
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
        private void LoadProductsToNoStockGrid()
        {
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\InventoryDB.mdf;Integrated Security=True";
            string query = "SELECT ProductID, ProductName, Category, SubCategory, Capital, Price, Stocks, CASE WHEN IsActive = 1 THEN 'Activated' ELSE 'Deactivated' END AS Status FROM Products WHERE Stocks = 0";
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    nostockgrid.DataSource = dt;
                    nostockgrid.Columns["ProductID"].HeaderText = "ID";
                    nostockgrid.Columns["ProductID"].Width = 40;
                    nostockgrid.Columns["ProductName"].HeaderText = "Product Name";
                    nostockgrid.Columns["Category"].HeaderText = "Category";
                    nostockgrid.Columns["SubCategory"].HeaderText = "Sub-Category";
                    nostockgrid.Columns["Capital"].HeaderText = "Capital (PHP)";
                    nostockgrid.Columns["Capital"].DefaultCellStyle.Format = "N2";
                    nostockgrid.Columns["Price"].HeaderText = "Price (PHP)";
                    nostockgrid.Columns["Price"].DefaultCellStyle.Format = "N2";
                    nostockgrid.Columns["Stocks"].HeaderText = "Stock Level";
                    nostockgrid.Columns["Status"].HeaderText = "Status";
                }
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
            nostockgrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(12, 17, 44);
            nostockgrid.DefaultCellStyle.SelectionForeColor = Color.White;

            nostockgrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 13, FontStyle.Bold);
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

        private void clearbtn_MouseDown(object sender, MouseEventArgs e)
        {
            clearbtn.BaseColor = Color.Gray;
            clearbtn.ForeColor = Color.White;
        }

        private void clearbtn_MouseUp(object sender, MouseEventArgs e)
        {
            clearbtn.BaseColor = Color.White;
            clearbtn.ForeColor = Color.FromArgb(12, 17, 44);
        }





        //========================
        //LOGS CATEGORY DROPDOWN FUNCTION
        //========================
        private void logscategdrop_SelectedIndexChanged(object sender, EventArgs e)
        {
            logssubcategdrop.Items.Clear();
            logssubcategdrop.Items.Add("All");

            switch (logscategdrop.SelectedItem.ToString())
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

                case "All":

                    break;
            }
            

            logssubcategdrop.SelectedIndex = 0; 
        }

        //=========================
        //FILTER BUTTON FUNCTION
        //=========================
        private void filterbtn_Click(object sender, EventArgs e)
        {
            if (logsgrid.DataSource == null) return;

            DataTable dt = (DataTable)logsgrid.DataSource;

            string category = logscategdrop.SelectedItem?.ToString();
            string subCategory = logssubcategdrop.SelectedItem?.ToString();

            List<string> filters = new List<string>();

            if (!string.IsNullOrEmpty(category) && category != "All")
            {
                filters.Add($"Category = '{category.Replace("'", "''")}'");
            }

            if (!string.IsNullOrEmpty(subCategory) && subCategory != "All")
            {
                filters.Add($"SubCategory = '{subCategory.Replace("'", "''")}'");
            }

            dt.DefaultView.RowFilter = string.Join(" AND ", filters);
        }



        //========================
        //DISPLAY LOGS TO LOGS GRID
        //========================
        private void LoadProductsToLogsGrid()
        {
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\InventoryDB.mdf;Integrated Security=True";
            string query = "SELECT l.LogID, p.Category, p.SubCategory, u.Username, p.ProductID, p.ProductName, l.ActionType, l.Quantity, l.UnitPrice, l.TotalPrice, l.LogDate, l.LogDescription, l.BatchID, CONVERT(VARCHAR(10), l.LogDate, 112) + '-' + LEFT(CAST(l.BatchID AS VARCHAR(50)), 5) AS BatchReference FROM Logs l INNER JOIN Products p on l.ProductID = p.ProductID INNER JOIN Users u on l.UserID = u.UserID ORDER BY l.LogDate DESC";
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    logsgrid.DataSource = dt;


                    
                    if (logsgrid.Columns["LogDescription"] !=null && logsgrid.Columns["ProductID"] !=null && logsgrid.Columns["Username"] !=null && logsgrid.Columns["Category"] != null && logsgrid.Columns["SubCategory"] != null)
                    {
                        logsgrid.Columns["LogDescription"].Visible = false;
                        logsgrid.Columns["ProductID"].Visible = false;
                        logsgrid.Columns["Username"].Visible = false;
                        logsgrid.Columns["Category"].Visible = false;
                        logsgrid.Columns["SubCategory"].Visible = false;
                    }


                   
                    if (logsgrid.Columns["LogID"] != null) logsgrid.Columns["LogID"].Visible = false;
                    if (logsgrid.Columns["BatchID"] != null) logsgrid.Columns["BatchID"].Visible = false;
                    
                    if (logsgrid.Columns["BatchReference"] != null)
                    {
                        logsgrid.Columns["BatchReference"].HeaderText = "Batch Ref";
                        logsgrid.Columns["BatchReference"].DisplayIndex = 0; 
                        logsgrid.Columns["BatchReference"].Width = 125;

                    }
                    logsgrid.Columns["ProductName"].HeaderText = "Product Name";
                    logsgrid.Columns["ActionType"].HeaderText = "Action";
                    logsgrid.Columns["Quantity"].HeaderText = "Quantity";
                    logsgrid.Columns["Quantity"].Width = 110;
                    logsgrid.Columns["UnitPrice"].HeaderText = "Unit Price";
                    logsgrid.Columns["TotalPrice"].HeaderText = "Total Price";
                    logsgrid.Columns["LogDate"].HeaderText = "Date & Time";

                    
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

        
                LogsFullDetails details = new LogsFullDetails( batchRef, productname, logId, username, prod, action, qty, price, total, date, desc);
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
            logsgrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            logsgrid.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            logsgrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            logsgrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            logsgrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.Black;

     
            logsgrid.EnableHeadersVisualStyles = false;

      
            logsgrid.RowTemplate.Height = 40;

        }



        //========================
        //LOGS CLEAR BUTTON FUNCTION
        //========================
        private void clearbtn_Click(object sender, EventArgs e)
        {

            if (logsgrid.SelectedRows.Count == 0)
            {
                ClearNoSelect clearnoselect = new ClearNoSelect("Please select at least one product to clear.");
                clearnoselect.ShowDialog();
                return;
            }
          
            ClearPrompt prompt = new ClearPrompt("How would you like to clear the logs?");
            prompt.ShowDialog();

            string query = "";
            List<int> ids = new List<int>();

            if (prompt.UserChoice == "Selected")
            {
                foreach (DataGridViewRow row in logsgrid.SelectedRows)
                    ids.Add(Convert.ToInt32(row.Cells["LogID"].Value));
                query = $"DELETE FROM Logs WHERE LogID IN ({string.Join(",", ids)})";
            }
            else if (prompt.UserChoice == "Batch")
            {
                foreach (DataGridViewRow row in logsgrid.SelectedRows)
                    ids.Add(Convert.ToInt32(row.Cells["LogID"].Value));
                query = $@"DELETE FROM Logs WHERE BatchID IN (SELECT BatchID FROM Logs WHERE LogID IN ({string.Join(",", ids)}))";
            }
            else if (prompt.UserChoice == "All")
            {
                if (MessageBox.Show("Are you ABSOLUTELY sure? This deletes everything.", "Warning", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    query = "DELETE FROM Logs";
            }

            if (!string.IsNullOrEmpty(query))
            {
                DB.ExecuteNonQuery(query);
                LoadProductsToGrid();
                RefreshAllGridsAfterFormClose();
                
            }

            
        }



        //========================
        //LOGS EXPORT BUTTON FUNCTION
        //========================
        private void exportbtn_Click(object sender, EventArgs e)
        {

            
            if (logsgrid.SelectedRows.Count == 0)
            {
                ExportNoSelect exportnoselect = new ExportNoSelect("Please select at least one log to export.");
                exportnoselect.ShowDialog();
                return;
            }

            List<int> selectedLogIds = new List<int>();
            foreach (DataGridViewRow row in logsgrid.SelectedRows)
            {
                selectedLogIds.Add(Convert.ToInt32(row.Cells["LogID"].Value));
            }

            
            ExportPrompt prompt = new ExportPrompt("How would you like to export the selected logs?");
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
            else
            {
                return;
            }

           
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
            

            allaccsgrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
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

       
    }
}
