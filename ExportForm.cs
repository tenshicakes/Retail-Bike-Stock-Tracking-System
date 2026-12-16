using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Capstone_Montalan
{
    public partial class ExportForm : Form
    {
        private List<int> _logIdsToExport;

        public ExportForm(List<int> logIds)
        {
            InitializeComponent();
            _logIdsToExport = logIds ?? new List<int>();
            LoadDataForPreview();
            SetupExpoGridStyle();
        }

        private void LoadDataForPreview()
        {
            if (_logIdsToExport.Count == 0)
                return;

            string idList = string.Join(",", _logIdsToExport);
            string query = $@"SELECT 
                                l.BatchID, 
                                l.LogID, 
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
                                CONVERT(VARCHAR(10), l.LogDate, 112) + '-' + LEFT(CAST(l.BatchID AS VARCHAR(50)), 5) AS BatchReference 
                              FROM Logs l 
                              INNER JOIN Products p ON l.ProductID = p.ProductID 
                              WHERE l.LogID IN ({idList})
                              ORDER BY l.LogDate DESC, l.BatchID, l.LogID ASC";

            DataTable dt = DB.GetTable(query);
            exportgrid.DataSource = dt;

            if (exportgrid.Columns["BatchID"] != null) exportgrid.Columns["BatchID"].Visible = false;
            if (exportgrid.Columns["LogID"] != null) exportgrid.Columns["LogID"].Visible = false;

            UpdateRemovebtn();
        }

        private void SetupExpoGridStyle()
        {
            if (exportgrid.Columns.Count == 0)
                return;

            // Header Text & Display Order
            exportgrid.Columns["BatchReference"].HeaderText = "Batch Ref";
            exportgrid.Columns["BatchReference"].DisplayIndex = 0;

            exportgrid.Columns["ProductName"].HeaderText = "Product Name";
            exportgrid.Columns["ProductName"].DisplayIndex = 1;

            exportgrid.Columns["ActionType"].HeaderText = "Action";
            exportgrid.Columns["ActionType"].DisplayIndex = 2;

            exportgrid.Columns["TransactionType"].HeaderText = "Transaction";
            exportgrid.Columns["TransactionType"].DisplayIndex = 3;

            exportgrid.Columns["Quantity"].HeaderText = "Qty";
            exportgrid.Columns["Quantity"].DisplayIndex = 4;
            exportgrid.Columns["Quantity"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            exportgrid.Columns["Capital"].HeaderText = "Capital";
            exportgrid.Columns["Capital"].DisplayIndex = 5;
            exportgrid.Columns["Capital"].DefaultCellStyle.Format = "N2";
            exportgrid.Columns["Capital"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            exportgrid.Columns["UnitPrice"].HeaderText = "Unit Price";
            exportgrid.Columns["UnitPrice"].DisplayIndex = 6;
            exportgrid.Columns["UnitPrice"].DefaultCellStyle.Format = "N2";
            exportgrid.Columns["UnitPrice"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            exportgrid.Columns["TotalPrice"].HeaderText = "Total Price";
            exportgrid.Columns["TotalPrice"].DisplayIndex = 7;
            exportgrid.Columns["TotalPrice"].DefaultCellStyle.Format = "N2";
            exportgrid.Columns["TotalPrice"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            exportgrid.Columns["LaborFee"].HeaderText = "Labor Fee";
            exportgrid.Columns["LaborFee"].DisplayIndex = 8;
            exportgrid.Columns["LaborFee"].DefaultCellStyle.Format = "N2";
            exportgrid.Columns["LaborFee"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            exportgrid.Columns["GrandPrice"].HeaderText = "Grand Price";
            exportgrid.Columns["GrandPrice"].DisplayIndex = 9;
            exportgrid.Columns["GrandPrice"].DefaultCellStyle.Format = "N2";
            exportgrid.Columns["GrandPrice"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            exportgrid.Columns["LogDate"].HeaderText = "Date & Time";
            exportgrid.Columns["LogDate"].DisplayIndex = 10;

            exportgrid.Columns["LogDescription"].HeaderText = "Description";
            exportgrid.Columns["LogDescription"].DisplayIndex = 11;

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
            saveFileDialog.FileName = "Inventory_Report_" + DateTime.Now.ToString("yyyyMMdd") + ".pdf";

            if (saveFileDialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                using (PdfWriter writer = new PdfWriter(saveFileDialog.FileName))
                using (PdfDocument pdf = new PdfDocument(writer))
                {
                    // Set the PDF page size explicitly to Short Bond Paper (US Letter)
                    pdf.SetDefaultPageSize(iText.Kernel.Geom.PageSize.LETTER);

                    using (Document document = new Document(pdf))
                    {
                        // Set page margins (top, right, bottom, left) in points
                        document.SetMargins(28, 28, 28, 28);

                        // Define fonts
                        PdfFont regularFont = PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA);
                        PdfFont boldFont = PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA_BOLD);

                        // Define colors matching your app theme
                        iText.Kernel.Colors.DeviceRgb primaryColor = new iText.Kernel.Colors.DeviceRgb(12, 17, 44);   // Dark Navy
                        iText.Kernel.Colors.DeviceRgb altRowColor = new iText.Kernel.Colors.DeviceRgb(245, 247, 250);   // Zebra striping gray
                        iText.Kernel.Colors.DeviceRgb borderColor = new iText.Kernel.Colors.DeviceRgb(218, 225, 233);   // Subtle border gray

                        // ==========================
                        // HEADER SECTION (Title + Logo)
                        // ==========================
                        Table headerTable = new Table(new float[] { 3f, 1f }); // 75% left, 25% right ratio
                        headerTable.SetWidth(iText.Layout.Properties.UnitValue.CreatePercentValue(100));
                        headerTable.SetMarginBottom(10);

                        // Left side: Title and Metadata

                        Cell leftHeaderCell = new Cell().SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                        leftHeaderCell.Add(new Paragraph("Alvin's Bike Repair Shop : Inventory Report")
                            .SetFont(boldFont)
                            .SetFontSize(16)
                            .SetFontColor(primaryColor)
                            .SetMarginBottom(5));

                        leftHeaderCell.Add(new Paragraph("Generated By: " + GlobalVariables.storedusername).SetFont(regularFont).SetFontSize(9));
                        leftHeaderCell.Add(new Paragraph("Date: " + DateTime.Now.ToString("MMMM dd, yyyy | hh:mm tt")).SetFont(regularFont).SetFontSize(9));
                        headerTable.AddCell(leftHeaderCell);

                        // Right side: Logo (Optional safeguard check if file exists)
                        Cell rightHeaderCell = new Cell().SetBorder(iText.Layout.Borders.Border.NO_BORDER)
                            .SetTextAlignment(iText.Layout.Properties.TextAlignment.RIGHT);

                        string logoPath = System.IO.Path.Combine(Application.StartupPath, "Resources", "your_logo.png");
                        if (System.IO.File.Exists(logoPath))
                        {
                            iText.Layout.Element.Image logo = new iText.Layout.Element.Image(iText.IO.Image.ImageDataFactory.Create(logoPath));
                            logo.ScaleToFit(50, 50);
                            rightHeaderCell.Add(logo);
                        }
                        headerTable.AddCell(rightHeaderCell);

                        document.Add(headerTable);

                        // Horizontal Divider Line
                        iText.Layout.Element.LineSeparator divider = new iText.Layout.Element.LineSeparator(new iText.Kernel.Pdf.Canvas.Draw.SolidLine(1f));
                        divider.SetFontColor(primaryColor);
                        document.Add(divider.SetMarginBottom(15));

                        // ==========================
                        // DATA TABLE SETUP (Ordered by Visual DisplayIndex)
                        // ==========================
                        List<DataGridViewColumn> visibleColumns = exportgrid.Columns
                            .Cast<DataGridViewColumn>()
                            .Where(c => c.Visible)
                            .OrderBy(c => c.DisplayIndex)
                            .ToList();

                        HashSet<string> rightAlignedCols = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                        {
                            "Capital", "UnitPrice", "TotalPrice", "LaborFee", "GrandPrice"
                        };

                        Table table = new Table(visibleColumns.Count);
                        table.SetWidth(iText.Layout.Properties.UnitValue.CreatePercentValue(100));

                        // Table Headers
                        foreach (DataGridViewColumn col in visibleColumns)
                        {
                            Cell headerCell = new Cell()
                                .Add(new Paragraph(col.HeaderText).SetFont(boldFont).SetFontColor(iText.Kernel.Colors.DeviceRgb.WHITE).SetFontSize(7.5f))
                                .SetBackgroundColor(primaryColor)
                                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                                .SetPadding(4);

                            table.AddHeaderCell(headerCell);
                        }

                        // Table Rows (With Zebra Striping & Formatted Values)
                        bool isAlternate = false;
                        foreach (DataGridViewRow row in exportgrid.Rows)
                        {
                            if (row.IsNewRow)
                                continue;

                            foreach (DataGridViewColumn col in visibleColumns)
                            {
                                string value = row.Cells[col.Index].FormattedValue?.ToString() ?? "";

                                iText.Layout.Properties.TextAlignment cellAlign = iText.Layout.Properties.TextAlignment.LEFT;
                                if (rightAlignedCols.Contains(col.Name))
                                    cellAlign = iText.Layout.Properties.TextAlignment.RIGHT;
                                else if (string.Equals(col.Name, "Quantity", StringComparison.OrdinalIgnoreCase))
                                    cellAlign = iText.Layout.Properties.TextAlignment.CENTER;

                                Cell cell = new Cell()
                                    .Add(new Paragraph(value).SetFont(regularFont).SetFontSize(7.5f))
                                    .SetTextAlignment(cellAlign)
                                    .SetPadding(4)
                                    .SetBorder(new iText.Layout.Borders.SolidBorder(borderColor, 0.5f));

                                if (isAlternate)
                                {
                                    cell.SetBackgroundColor(altRowColor);
                                }

                                table.AddCell(cell);
                            }
                            isAlternate = !isAlternate;
                        }

                        document.Add(table);

                        // Total Records Count
                        int count = exportgrid.Rows.Cast<DataGridViewRow>().Count(r => !r.IsNewRow);
                        Paragraph totalParagraph = new Paragraph("Total Records: " + count)
                            .SetFont(boldFont)
                            .SetFontSize(10)
                            .SetFontColor(primaryColor)
                            .SetTextAlignment(iText.Layout.Properties.TextAlignment.RIGHT)
                            .SetMarginTop(10)
                            .SetMarginBottom(40);

                        document.Add(totalParagraph);

                        // ==========================
                        // SIGNATURE / SIGN-OFF BLOCK
                        // ==========================
                        Table sigTable = new Table(2);
                        sigTable.SetWidth(iText.Layout.Properties.UnitValue.CreatePercentValue(100));

                        Cell sigCell1 = new Cell().SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                        sigCell1.Add(new Paragraph("Prepared By:").SetFont(regularFont).SetFontSize(9));
                        sigCell1.Add(new Paragraph("\n___________________________________").SetFont(boldFont).SetFontSize(9));
                        sigCell1.Add(new Paragraph(GlobalVariables.storedusername).SetFont(regularFont).SetFontSize(9));

                        Cell sigCell2 = new Cell().SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                        sigCell2.Add(new Paragraph("Approved By:").SetFont(regularFont).SetFontSize(9));
                        sigCell2.Add(new Paragraph("\n___________________________________").SetFont(boldFont).SetFontSize(9));
                        sigCell2.Add(new Paragraph("Owner / Administrator").SetFont(regularFont).SetFontSize(9));

                        sigTable.AddCell(sigCell1);
                        sigTable.AddCell(sigCell2);
                        sigTable.SetKeepTogether(true);

                        document.Add(sigTable);
                    }
                }

                MessageBox.Show("PDF generated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PDF Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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


        //==========================
        // SECOND VERSION
        //==========================
        /*
        private void generatebtn_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "PDF files (*.pdf)|*.pdf";
            saveFileDialog.FileName = "Inventory_Report_" + DateTime.Now.ToString("yyyyMMdd") + ".pdf";

            if (saveFileDialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                using (PdfWriter writer = new PdfWriter(saveFileDialog.FileName))
                using (PdfDocument pdf = new PdfDocument(writer))
                using (Document document = new Document(pdf))
                {
                    // Set page margins (top, right, bottom, left) in points
                    document.SetMargins(36, 36, 36, 36);

                    // Define fonts for iText 7
                    PdfFont regularFont = PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA);
                    PdfFont boldFont = PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA_BOLD);

                    // Define professional color palette matching your app
                    iText.Kernel.Colors.DeviceRgb primaryColor = new iText.Kernel.Colors.DeviceRgb(12, 17, 44);   // Dark Navy
                    iText.Kernel.Colors.DeviceRgb altRowColor = new iText.Kernel.Colors.DeviceRgb(245, 247, 250);   // Zebra striping gray
                    iText.Kernel.Colors.DeviceRgb borderColor = new iText.Kernel.Colors.DeviceRgb(218, 225, 233);   // Subtle border gray

                    // ==========================
                    // HEADER / TITLE SECTION
                    // ==========================
                    Paragraph title = new Paragraph("INVENTORY EXPORT REPORT")
                        .SetFont(boldFont)
                        .SetFontSize(18)
                        .SetFontColor(primaryColor)
                        .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                        .SetMarginBottom(15);

                    document.Add(title);

                    // Metadata info block
                    Table infoTable = new Table(2);
                    infoTable.SetWidth(iText.Layout.Properties.UnitValue.CreatePercentValue(100));
                    infoTable.SetMarginBottom(20);

                    infoTable.AddCell(new Cell().Add(new Paragraph("Generated By: " + GlobalVariables.storedusername).SetFont(regularFont).SetFontSize(10)).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
                    infoTable.AddCell(new Cell().Add(new Paragraph("Date: " + DateTime.Now.ToString("MMMM dd, yyyy")).SetFont(regularFont).SetFontSize(10)).SetTextAlignment(iText.Layout.Properties.TextAlignment.RIGHT).SetBorder(iText.Layout.Borders.Border.NO_BORDER));

                    infoTable.AddCell(new Cell().Add(new Paragraph("Time: " + DateTime.Now.ToString("hh:mm tt")).SetFont(regularFont).SetFontSize(10)).SetBorder(iText.Layout.Borders.Border.NO_BORDER));
                    infoTable.AddCell(new Cell().Add(new Paragraph("").SetFont(regularFont).SetFontSize(10)).SetBorder(iText.Layout.Borders.Border.NO_BORDER));

                    document.Add(infoTable);

                    // ==========================
                    // DATA TABLE SETUP
                    // ==========================
                    List<DataGridViewColumn> visibleColumns = exportgrid.Columns
                        .Cast<DataGridViewColumn>()
                        .Where(c => c.Visible)
                        .ToList();

                    Table table = new Table(visibleColumns.Count);
                    table.SetWidth(iText.Layout.Properties.UnitValue.CreatePercentValue(100));

                    // ==========================
                    // TABLE HEADERS
                    // ==========================
                    foreach (DataGridViewColumn col in visibleColumns)
                    {
                        Cell headerCell = new Cell()
                            .Add(new Paragraph(col.HeaderText).SetFont(boldFont).SetFontColor(iText.Kernel.Colors.DeviceRgb.WHITE).SetFontSize(10))
                            .SetBackgroundColor(primaryColor)
                            .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                            .SetPadding(8);

                        table.AddHeaderCell(headerCell);
                    }

                    // ==========================
                    // TABLE ROWS (WITH ZEBRA STRIPING)
                    // ==========================
                    bool isAlternate = false;
                    foreach (DataGridViewRow row in exportgrid.Rows)
                    {
                        if (row.IsNewRow)
                            continue;

                        foreach (DataGridViewColumn col in visibleColumns)
                        {
                            string value = row.Cells[col.Index].Value?.ToString() ?? "";

                            Cell cell = new Cell()
                                .Add(new Paragraph(value).SetFont(regularFont).SetFontSize(9))
                                .SetPadding(6)
                                .SetBorder(new iText.Layout.Borders.SolidBorder(borderColor, 0.5f));

                            if (isAlternate)
                            {
                                cell.SetBackgroundColor(altRowColor);
                            }

                            table.AddCell(cell);
                        }
                        isAlternate = !isAlternate;
                    }

                    document.Add(table);

                    // ==========================
                    // TOTAL RECORDS FOOTER
                    // ==========================
                    int count = exportgrid.Rows.Cast<DataGridViewRow>()
                           .Count(r => !r.IsNewRow);

                    Paragraph totalParagraph = new Paragraph("Total Records: " + count)
                        .SetFont(boldFont)
                        .SetFontSize(11)
                        .SetFontColor(primaryColor)
                        .SetTextAlignment(iText.Layout.Properties.TextAlignment.RIGHT)
                        .SetMarginTop(15);

                    document.Add(totalParagraph);
                }

                MessageBox.Show("PDF generated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Safely close the export form
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PDF Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        */


        //==========================
        //OIRIGNAL VERSION
        //==========================
        /*private void generatebtn_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "PDF files (*.pdf)|*.pdf";
            saveFileDialog.FileName = "Inventory_Report_" + DateTime.Now.ToString("yyyyMMdd") + ".pdf";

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
        */
    





