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

        public LogInfoForm(DataTable data, string action)
        {
            InitializeComponent();
            SetupGridStyle();
            _currentBatchID = Guid.NewGuid(); 
            _dataToProcess = data;
            _action = action;
            InitializeFormContent();
            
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


            if (_dataToProcess != null && _dataToProcess.Rows.Count > 0)
            {
                logformgrid.DataSource = _dataToProcess;

                if (!logformgrid.Columns.Contains("Quantity"))
                {
                    DataGridViewTextBoxColumn qtyCol = new DataGridViewTextBoxColumn();
                    qtyCol.Name = "Quantity";
                    qtyCol.HeaderText = "Quantity";
                    logformgrid.Columns.Add(qtyCol);
                }
            }


            logformgrid.ReadOnly = false;

            foreach (DataGridViewColumn col in logformgrid.Columns)
            {
                col.ReadOnly = true;
            }

            logformgrid.Columns["Quantity"].ReadOnly = false;
            logformgrid.Columns["Quantity"].DefaultCellStyle.BackColor = Color.White;  
            logformgrid.Columns["ProductID"].HeaderText = "ID";
            logformgrid.Columns["ProductName"].HeaderText = "Name";  
            logformgrid.Columns["Price"].HeaderText = "Price (PHP)";
        }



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
            
            logformgrid.RowHeadersDefaultCellStyle.SelectionBackColor = Color.White; 

        }



        private void logformgrid_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {

            if (e.ColumnIndex == logformgrid.Columns["Quantity"].Index && e.RowIndex >= 0)
            {
                CalculateTotal();
            }
        }






        //=============================================================
        // Calculation of the total based on Quantity and Price columns
        //=============================================================
        private void CalculateTotal()
        {
            decimal grandTotal = 0;

            foreach (DataGridViewRow row in logformgrid.Rows)
            {

                string qtyString = row.Cells["Quantity"].Value?.ToString();
                string priceString = row.Cells["Price"].Value?.ToString();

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




        private void logformgrid_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (logformgrid.IsCurrentCellDirty)
            {
                logformgrid.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }




        //==========================================
        // Event handler for the Submit button click
        //==========================================
        private void submitbtn_Click(object sender, EventArgs e)
        {
        
            foreach (DataGridViewRow row in logformgrid.Rows)
            {
                int currentStock = Convert.ToInt32(row.Cells["Stocks"].Value);
                int qtyToProcess = Convert.ToInt32(row.Cells["Quantity"].Value);

               
                if (qtyToProcess <= 0)
                {

                    LogInfoFormNoQuantity noquantity = new LogInfoFormNoQuantity("Please enter a valid quantity for all items!");
                    noquantity.ShowDialog();
                    return;
                    
                }

                
                if (_action == "Stock-out" && qtyToProcess > currentStock)
                {
                    MessageBox.Show($"Cannot deduct {qtyToProcess} from {row.Cells["ProductName"].Value}. Only {currentStock} in stock.");
                    return; 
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
                        decimal total = qty * price; 

                        
                        string updateQuery = (_action == "Stock-in")
                            ? "UPDATE Products SET Stocks = Stocks + @qty WHERE ProductID = @id"
                            : "UPDATE Products SET Stocks = Stocks - @qty WHERE ProductID = @id";

                        using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@qty", qty);
                            cmd.Parameters.AddWithValue("@id", productId);
                            cmd.ExecuteNonQuery();
                        }

                        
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


        //===============================================
        // Block non-number inputs in the Quantity column
        //===============================================
        private void logformgrid_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {

            if (logformgrid.CurrentCell.OwningColumn.Name == "Quantity")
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

        private void logformgrid_CellValueChanged(object sender, EventArgs e)
        {

        }

        private void LogInforForm_Click(object sender, EventArgs e)
        {

        }

        private void logformgrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

       
    }
}
