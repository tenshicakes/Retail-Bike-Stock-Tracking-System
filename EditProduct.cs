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
    public partial class EditProduct : Form
    {
        
        public EditProduct(DataGridViewSelectedRowCollection selectedRows)
        {
            InitializeComponent();
            SetupGridStyle();
            LoadSelectedDataToGrid(selectedRows);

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

            editproductsgrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            editproductsgrid.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            editproductsgrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            editproductsgrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            editproductsgrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.Black;

            editproductsgrid.EnableHeadersVisualStyles = false;
            editproductsgrid.RowTemplate.Height = 40;
            editproductsgrid.Columns.Clear();
            

        
            editproductsgrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductID", HeaderText = "Product ID", ReadOnly = true, Visible = false });
            editproductsgrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductName", HeaderText = "Product Name" });

            DataGridViewComboBoxColumn catCol = new DataGridViewComboBoxColumn { Name = "Category", HeaderText = "Category" };
            catCol.Items.AddRange("Whole Bikes", "Bike Parts", "Accessories");
            catCol.FlatStyle = FlatStyle.Flat; 
            editproductsgrid.Columns.Add(catCol);

            DataGridViewComboBoxColumn subCatCol = new DataGridViewComboBoxColumn { Name = "SubCategory", HeaderText = "SubCategory" };
            subCatCol.FlatStyle = FlatStyle.Flat;
            editproductsgrid.Columns.Add(subCatCol);

            editproductsgrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Price", HeaderText = "Price" });
            editproductsgrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Stocks", HeaderText = "Stocks", ReadOnly = true, Visible = false });

            editproductsgrid.EditingControlShowing += editproductsgrid_EditingControlShowing;
            editproductsgrid.CellValueChanged += editproductsgrid_CellValueChanged;
        }

        private void LoadSelectedDataToGrid(DataGridViewSelectedRowCollection selectedRows)
        {
            foreach (DataGridViewRow sourceRow in selectedRows)
            {
                int rowIndex = editproductsgrid.Rows.Add();
                DataGridViewRow newRow = editproductsgrid.Rows[rowIndex];

                string cat = sourceRow.Cells["Category"].Value?.ToString() ?? "";
                string subCat = sourceRow.Cells["SubCategory"].Value?.ToString() ?? "";
                DataGridViewComboBoxCell subCell = (DataGridViewComboBoxCell)newRow.Cells["SubCategory"];
                PopulateSubCategoryCell(subCell, cat);

                newRow.Cells["ProductID"].Value = sourceRow.Cells["ProductID"].Value;
                newRow.Cells["ProductName"].Value = sourceRow.Cells["ProductName"].Value;
                newRow.Cells["Category"].Value = cat;
                newRow.Cells["SubCategory"].Value = subCat;
                newRow.Cells["Price"].Value = sourceRow.Cells["Price"].Value;
                newRow.Cells["Stocks"].Value = sourceRow.Cells["Stocks"].Value;
            }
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
            {
              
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

     
                if (editproductsgrid.CurrentCell.OwningColumn.Name == "Price" && e.Control is TextBox tb)
                {
                    tb.KeyPress -= PriceTextBox_KeyPress;
                    tb.KeyPress += PriceTextBox_KeyPress;
                }
            }
        }

        private void editproductsgrid_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && editproductsgrid.Columns[e.ColumnIndex].Name == "Category")
            {
                string newCategory = editproductsgrid.Rows[e.RowIndex].Cells["Category"].Value?.ToString() ?? "";

                DataGridViewComboBoxCell subCell = (DataGridViewComboBoxCell)editproductsgrid.Rows[e.RowIndex].Cells["SubCategory"];
                PopulateSubCategoryCell(subCell, newCategory);

       
                editproductsgrid.Rows[e.RowIndex].Cells["SubCategory"].Value = null;
            }
        }

        private void PriceTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = sender as TextBox;

            
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true; 
            }

            
            if (e.KeyChar == '.' && tb.Text.IndexOf('.') > -1)
            {
                e.Handled = true;
            }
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

        }

        private void savebtn_Click(object sender, EventArgs e)
        {
            editproductsgrid.EndEdit();
            
            DialogResult dialogResult = MessageBox.Show("Are you sure you want to save these changes?", "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dialogResult == DialogResult.Yes)
            {
             
                List<string> queries = new List<string>();
                List<SqlParameter[]> allParameters = new List<SqlParameter[]>();

              
                foreach (DataGridViewRow row in editproductsgrid.Rows)
                {
                    string query = @"UPDATE Products 
                             SET ProductName = @Name, 
                                 Category = @Cat, 
                                 SubCategory = @SubCat, 
                                 Price = @Price 
                             WHERE ProductID = @ID";
                    queries.Add(query);

                    
                    SqlParameter[] rowParams = new SqlParameter[]
                    {
                new SqlParameter("@Name", row.Cells["ProductName"].Value),
                new SqlParameter("@Cat", row.Cells["Category"].Value),
                new SqlParameter("@SubCat", row.Cells["SubCategory"].Value),
                new SqlParameter("@Price", row.Cells["Price"].Value),
                new SqlParameter("@ID", row.Cells["ProductID"].Value)
                    };
                    allParameters.Add(rowParams);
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
