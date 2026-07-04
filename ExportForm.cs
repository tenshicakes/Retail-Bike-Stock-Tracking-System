using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using System.IO;

namespace Capstone_Montalan
{
    public partial class ExportForm : Form
    {
        private List<int> _logIdsToExport;
        public ExportForm(List<int> logIds)
        {
            InitializeComponent();
            _logIdsToExport = logIds;
            LoadDataForPreview();
            SetupExpoGridStyle();   
        }


        private void LoadDataForPreview()
        {
            string idList = string.Join(",", _logIdsToExport);
            // Use the same JOIN query you used for your main grid
            string query = $@"SELECT l.BatchID, l.LogID, p.ProductName, l.ActionType, l.Quantity, 
                                 l.UnitPrice, l.TotalPrice, l.LogDate, l.LogDescription, CONVERT(VARCHAR(10), l.LogDate, 112) + '-' + LEFT(CAST(l.BatchID AS VARCHAR(50)), 4) AS BatchReference 
                          FROM Logs l 
                          INNER JOIN Products p ON l.ProductID = p.ProductID 
                          WHERE l.LogID IN ({idList})";

            DataTable dt = DB.GetTable(query);
            exportgrid.DataSource = dt;

            if (exportgrid.Columns["BatchID"] != null) exportgrid.Columns["BatchID"].Visible = false;
            if (exportgrid.Columns["LogID"] != null) exportgrid.Columns["LogID"].Visible = false;

            UpdateRemovebtn();
        }

        
        private void SetupExpoGridStyle()
        {
            // Header Text Format
            
            exportgrid.Columns["ProductName"].HeaderText = "Product Name";
            exportgrid.Columns["ActionType"].HeaderText = "Action";
            exportgrid.Columns["Quantity"].HeaderText = "Quantity";
            exportgrid.Columns["UnitPrice"].HeaderText = "Unit Price";
            exportgrid.Columns["TotalPrice"].HeaderText = "Total Price";
            exportgrid.Columns["LogDate"].HeaderText = "Date & Time";
            exportgrid.Columns["LogDescription"].HeaderText = "Description";
            exportgrid.Columns["BatchReference"].HeaderText = "Batch Ref";
            exportgrid.Columns["BatchReference"].DisplayIndex = 2;



            // Background and base settings
            exportgrid.BackgroundColor = Color.White;
            exportgrid.BorderStyle = BorderStyle.None;
            exportgrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            exportgrid.RowHeadersVisible = false;
            exportgrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            exportgrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            exportgrid.MultiSelect = true;
            exportgrid.ReadOnly = true;
            exportgrid.AllowUserToAddRows = false;

            // Font and Style for the content cells
            exportgrid.DefaultCellStyle.Font = new Font("Segoe UI", 8, FontStyle.Regular);
            exportgrid.DefaultCellStyle.BackColor = Color.White;
            exportgrid.DefaultCellStyle.ForeColor = Color.Black;
            exportgrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(12, 17, 44);
            exportgrid.DefaultCellStyle.SelectionForeColor = Color.White;

            // Font and Style for the Column Headers
            exportgrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            exportgrid.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            exportgrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            exportgrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            exportgrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.Black;

            // Required for custom header background colors to show
            exportgrid.EnableHeadersVisualStyles = false;

            // Height for the rows so they don't look cramped
            exportgrid.RowTemplate.Height = 40;
        }

        






        private void ExportForm_Load(object sender, EventArgs e)
        {

        }

        private void foxButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }





        private void generatebtn_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "PDF files (*.pdf)|*.pdf";
            saveFileDialog.FileName = ".pdf";
            

            if (saveFileDialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                using (PdfWriter writer = new PdfWriter(saveFileDialog.FileName))
                using (PdfDocument pdf = new PdfDocument(writer))
                using (Document document = new Document(pdf))
                {
                    // ==========================
                    // TITLE
                    // ==========================
                    document.Add(
                        new Paragraph("Inventory Export Report")
                        .SetFontSize(20)
                        .SetTextAlignment(TextAlignment.CENTER)
                    );



                    document.Add(new Paragraph(" "));
                    document.Add(new Paragraph(" "));
                    document.Add(new Paragraph(" "));


                    document.Add(new Paragraph("Generated By : " + GlobalVariables.storedusername));
                    document.Add(new Paragraph("Date : " + DateTime.Now.ToString("MMMM dd, yyyy")));
                    document.Add(new Paragraph("Time : " + DateTime.Now.ToString("hh:mm tt")));

                    document.Add(new Paragraph("-----------------------------------------------"));


                    // ==========================
                    // EXPORT ONLY VISIBLE COLUMNS
                    // ==========================
                    List<DataGridViewColumn> visibleColumns = exportgrid.Columns
                        .Cast<DataGridViewColumn>()
                        .Where(c => c.Visible)
                        .ToList();

                    Table table = new Table(visibleColumns.Count);
                    table.SetWidth(UnitValue.CreatePercentValue(100));



                    // ==========================
                    // HEADERS
                    // ==========================


                    foreach (DataGridViewColumn col in visibleColumns)
                    {
                        table.AddHeaderCell(
                            new Cell().Add(new Paragraph(col.HeaderText)
                        ));
                    }
                    // ==========================
                    // ROWS
                    // ==========================
                    foreach (DataGridViewRow row in exportgrid.Rows)
                    {
                        if (row.IsNewRow)
                            continue;

                        foreach (DataGridViewColumn col in visibleColumns)
                        {
                            string value = row.Cells[col.Index].Value?.ToString() ?? "";

                            table.AddCell(
                                new Cell().Add(new Paragraph(value))
                            );
                        }
                    }

                    document.Add(table);

                    // ==========================
                    // TOTAL RECORDS
                    // ==========================

                    int count = exportgrid.Rows.Cast<DataGridViewRow>()
                           .Count(r => !r.IsNewRow);

                    document.Add(
                        new Paragraph("Total Records : " + count)
                        
                        );


                }

                MessageBox.Show("PDF generated successfully!");
                ExportForm.ActiveForm.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "PDF Error");
            }
        }

        private void foxButton2_Click(object sender, EventArgs e)
        {
            if (exportgrid.SelectedRows.Count > 0)
            {
                exportgrid.Rows.Remove(exportgrid.SelectedRows[0]);
                UpdateRemovebtn();
            }
        }

        private void UpdateRemovebtn()
        {
            int rowCount = exportgrid.Rows.Cast<DataGridViewRow>()
                                          .Count(r => !r.IsNewRow);

            removebtn.Enabled = rowCount > 1;
        }
    }
}




