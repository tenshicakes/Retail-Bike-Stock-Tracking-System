using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Capstone_Montalan
{
    public partial class LogInfoForm : Form
    {
        private DataTable _dataToProcess;
        private string _action;
        private Guid _currentBatchID;

        // YOUR CONSTRUCTOR
        public LogInfoForm(DataTable data, string action)
        {
            InitializeComponent();
            SetupGridStyle();
            _currentBatchID = Guid.NewGuid(); 
            _dataToProcess = data;
            _action = action;
            InitializeFormContent();
            
        }







        // Initialize form content based on the action type and data
        private void InitializeFormContent()
        {
            // 1. Set indicator color based on action type
            if (_action == "Stock-out")
            {
                indicator.BackColor = Color.FromArgb(255, 192, 192); // Light Red
            }
            else
            {
                indicator.BackColor = Color.FromArgb(192, 255, 192); // Light Green
            }
            // 2. Labels

            actiontype.Text = _action;
            userorname.Text = GlobalVariables.storedusername;
            dateandtime.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");


            
            // 3. Grid Setup
            if (_dataToProcess != null && _dataToProcess.Rows.Count > 0)
            {
                logformgrid.DataSource = _dataToProcess;

                // Add Quantity column if it doesn't exist
                if (!logformgrid.Columns.Contains("Quantity"))
                {
                    DataGridViewTextBoxColumn qtyCol = new DataGridViewTextBoxColumn();
                    qtyCol.Name = "Quantity";
                    qtyCol.HeaderText = "Quantity";
                    logformgrid.Columns.Add(qtyCol);
                }
            }

            // Lock everything
            logformgrid.ReadOnly = false;

            // Loop through all columns and make them read-only by default
            foreach (DataGridViewColumn col in logformgrid.Columns)
            {
                col.ReadOnly = true;
            }

            // EXCEPT for the Quantity column
            logformgrid.Columns["Quantity"].ReadOnly = false;
            logformgrid.Columns["Quantity"].DefaultCellStyle.BackColor = Color.White;  
            logformgrid.Columns["ProductID"].HeaderText = "ID";
            logformgrid.Columns["ProductName"].HeaderText = "Name";  
            logformgrid.Columns["Price"].HeaderText = "Price (PHP)";
        }





        // Setup the grid's visual style
        private void SetupGridStyle()
        {
           
            logformgrid.RowTemplate.Height = 30;
            logformgrid.RowHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(60, 60, 60);



            logformgrid.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            logformgrid.DefaultCellStyle.BackColor = Color.White;
            logformgrid.DefaultCellStyle.ForeColor = Color.Black;
            logformgrid.DefaultCellStyle.SelectionBackColor = Color.White;
            logformgrid.DefaultCellStyle.SelectionForeColor = Color.Black;

            logformgrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            logformgrid.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            logformgrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            logformgrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            logformgrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.Black;
            
            logformgrid.RowHeadersDefaultCellStyle.SelectionBackColor = Color.White; // Match your row background

        }






        // Event handler for when a cell value changes in the DataGridView
        private void logformgrid_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            // Only trigger if the Quantity column was changed
            if (e.ColumnIndex == logformgrid.Columns["Quantity"].Index && e.RowIndex >= 0)
            {
                CalculateTotal();
            }
        }







        // Calculate the total based on Quantity and Price columns
        private void CalculateTotal()
        {
            decimal grandTotal = 0;

            foreach (DataGridViewRow row in logformgrid.Rows)
            {
                // Get values safely
                string qtyString = row.Cells["Quantity"].Value?.ToString();
                string priceString = row.Cells["Price"].Value?.ToString();

                if (decimal.TryParse(qtyString, out decimal qty) && decimal.TryParse(priceString, out decimal price))
                {
                    grandTotal += (qty * price);
                }
            }

            // Update your label
            total.Text = "Total: PHP " + grandTotal.ToString("N2");
        }







        private void cancelbtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }




        //for the CellValueChanged event AND CurrentCellDirtyStateChanged
        private void logformgrid_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (logformgrid.IsCurrentCellDirty)
            {
                logformgrid.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }








        private void logformgrid_CellValueChanged(object sender, EventArgs e)
        {

        }

        private void LogInforForm_Click(object sender, EventArgs e)
        {

        }

        private void logformgrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }








        //============================
        // Event handler for the Submit button click
        //============================
        private void submitbtn_Click(object sender, EventArgs e)
        {
            // VALIDATION - Check if any Quantity cell is null, empty, or zero
            foreach (DataGridViewRow row in logformgrid.Rows)
            {
                int currentStock = Convert.ToInt32(row.Cells["Stocks"].Value);
                int qtyToProcess = Convert.ToInt32(row.Cells["Quantity"].Value);

                // Check if quantity is empty or zero
                if (qtyToProcess <= 0)
                {

                    LogInfoFormNoQuantity noquantity = new LogInfoFormNoQuantity("Please enter a valid quantity for all items!");
                    noquantity.ShowDialog();
                    return;
                    
                }

                // NEW: If it's a Stock-out, ensure we don't go negative
                if (_action == "Stock-out" && qtyToProcess > currentStock)
                {
                    MessageBox.Show($"Cannot deduct {qtyToProcess} from {row.Cells["ProductName"].Value}. Only {currentStock} in stock.");
                    return; // Stops the transaction
                }
            }





            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\InventoryDB.mdf;Integrated Security=True";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    foreach (DataGridViewRow row in logformgrid.Rows)
                    {
                        int productId = Convert.ToInt32(row.Cells["ProductID"].Value);
                        int qty = Convert.ToInt32(row.Cells["Quantity"].Value);
                        decimal price = Convert.ToDecimal(row.Cells["Price"].Value);
                        decimal total = qty * price; // Per-item total

                        // 1. UPDATE PRODUCTS TABLE
                        string updateQuery = (_action == "Stock-in")
                            ? "UPDATE Products SET Stocks = Stocks + @qty WHERE ProductID = @id"
                            : "UPDATE Products SET Stocks = Stocks - @qty WHERE ProductID = @id";

                        using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@qty", qty);
                            cmd.Parameters.AddWithValue("@id", productId);
                            cmd.ExecuteNonQuery();
                        }

                        // 2. INSERT INTO LOGS TABLE
                        string logQuery = @"INSERT INTO Logs (UserID, ProductID, ActionType, Quantity, UnitPrice, LogDate, LogDescription, BatchID) 
                                   VALUES (@uid, @pid, @action, @qty, @uprice, @date, @desc, @batchid)";

                        using (SqlCommand cmd = new SqlCommand(logQuery, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@uid", GlobalVariables.storeduserid); 
                            cmd.Parameters.AddWithValue("@pid", productId);
                            cmd.Parameters.AddWithValue("@action", actiontype.Text);
                            cmd.Parameters.AddWithValue("@qty", qty);
                            cmd.Parameters.AddWithValue("@uprice", price);
                            cmd.Parameters.AddWithValue("@date", DateTime.Parse(dateandtime.Text));
                            cmd.Parameters.AddWithValue("@desc", description.Text);
                            cmd.Parameters.AddWithValue("@batchid", _currentBatchID);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    TransacSuccess sucess = new TransacSuccess("Transaction Successful!");
                    sucess.ShowDialog();
                    
                    this.Close();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void descriptionlabel_Click(object sender, EventArgs e)
        {

        }

        private void datetimelabel_Click(object sender, EventArgs e)
        {

        }

        private void actionlabel_Click(object sender, EventArgs e)
        {

        }

        private void foxBigLabel2_Click(object sender, EventArgs e)
        {

        }
    }
}
