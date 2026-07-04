namespace Capstone_Montalan
{
    partial class ExportForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.exportgrid = new System.Windows.Forms.DataGridView();
            this.materialCard1 = new ReaLTaiizor.Controls.MaterialCard();
            this.generatebtn = new ReaLTaiizor.Controls.FoxButton();
            this.cancelbtn = new ReaLTaiizor.Controls.FoxButton();
            this.removebtn = new ReaLTaiizor.Controls.FoxButton();
            this.foxBigLabel1 = new ReaLTaiizor.Controls.FoxBigLabel();
            this.foxBigLabel2 = new ReaLTaiizor.Controls.FoxBigLabel();
            ((System.ComponentModel.ISupportInitialize)(this.exportgrid)).BeginInit();
            this.materialCard1.SuspendLayout();
            this.SuspendLayout();
            // 
            // exportgrid
            // 
            this.exportgrid.AllowUserToAddRows = false;
            this.exportgrid.AllowUserToResizeColumns = false;
            this.exportgrid.AllowUserToResizeRows = false;
            this.exportgrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.exportgrid.BackgroundColor = System.Drawing.Color.White;
            this.exportgrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.exportgrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.exportgrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.exportgrid.Location = new System.Drawing.Point(14, 14);
            this.exportgrid.Name = "exportgrid";
            this.exportgrid.ReadOnly = true;
            this.exportgrid.RowHeadersVisible = false;
            this.exportgrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.exportgrid.Size = new System.Drawing.Size(857, 315);
            this.exportgrid.TabIndex = 0;
            // 
            // materialCard1
            // 
            this.materialCard1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.materialCard1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.materialCard1.Controls.Add(this.exportgrid);
            this.materialCard1.Depth = 0;
            this.materialCard1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialCard1.Location = new System.Drawing.Point(24, 207);
            this.materialCard1.Margin = new System.Windows.Forms.Padding(14);
            this.materialCard1.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.materialCard1.Name = "materialCard1";
            this.materialCard1.Padding = new System.Windows.Forms.Padding(14);
            this.materialCard1.Size = new System.Drawing.Size(885, 343);
            this.materialCard1.TabIndex = 2;
            // 
            // generatebtn
            // 
            this.generatebtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.generatebtn.BackColor = System.Drawing.Color.Transparent;
            this.generatebtn.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(44)))));
            this.generatebtn.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.generatebtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.generatebtn.DisabledBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.generatebtn.DisabledBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(209)))), ((int)(((byte)(209)))));
            this.generatebtn.DisabledTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(178)))), ((int)(((byte)(190)))));
            this.generatebtn.DownColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(232)))), ((int)(((byte)(232)))));
            this.generatebtn.EnabledCalc = true;
            this.generatebtn.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.generatebtn.ForeColor = System.Drawing.Color.White;
            this.generatebtn.Location = new System.Drawing.Point(733, 578);
            this.generatebtn.Name = "generatebtn";
            this.generatebtn.OverColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(44)))));
            this.generatebtn.Size = new System.Drawing.Size(176, 66);
            this.generatebtn.TabIndex = 3;
            this.generatebtn.Text = "Generate ";
            this.generatebtn.Click += new ReaLTaiizor.Util.FoxBase.ButtonFoxBase.ClickEventHandler(this.generatebtn_Click);
            // 
            // cancelbtn
            // 
            this.cancelbtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.cancelbtn.BackColor = System.Drawing.Color.Transparent;
            this.cancelbtn.BaseColor = System.Drawing.Color.White;
            this.cancelbtn.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(193)))), ((int)(((byte)(193)))));
            this.cancelbtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cancelbtn.DisabledBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.cancelbtn.DisabledBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(209)))), ((int)(((byte)(209)))));
            this.cancelbtn.DisabledTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(178)))), ((int)(((byte)(190)))));
            this.cancelbtn.DownColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(232)))), ((int)(((byte)(232)))));
            this.cancelbtn.EnabledCalc = true;
            this.cancelbtn.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cancelbtn.ForeColor = System.Drawing.Color.Black;
            this.cancelbtn.Location = new System.Drawing.Point(540, 578);
            this.cancelbtn.Margin = new System.Windows.Forms.Padding(14);
            this.cancelbtn.Name = "cancelbtn";
            this.cancelbtn.OverColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.cancelbtn.Size = new System.Drawing.Size(176, 66);
            this.cancelbtn.TabIndex = 4;
            this.cancelbtn.Text = "Cancel";
            this.cancelbtn.Click += new ReaLTaiizor.Util.FoxBase.ButtonFoxBase.ClickEventHandler(this.foxButton1_Click);
            // 
            // removebtn
            // 
            this.removebtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.removebtn.BackColor = System.Drawing.Color.Transparent;
            this.removebtn.BaseColor = System.Drawing.Color.White;
            this.removebtn.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(193)))), ((int)(((byte)(193)))));
            this.removebtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.removebtn.DisabledBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.removebtn.DisabledBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(209)))), ((int)(((byte)(209)))));
            this.removebtn.DisabledTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(178)))), ((int)(((byte)(190)))));
            this.removebtn.DownColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(232)))), ((int)(((byte)(232)))));
            this.removebtn.EnabledCalc = true;
            this.removebtn.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.removebtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.removebtn.Location = new System.Drawing.Point(775, 135);
            this.removebtn.Margin = new System.Windows.Forms.Padding(10);
            this.removebtn.Name = "removebtn";
            this.removebtn.OverColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.removebtn.Size = new System.Drawing.Size(134, 48);
            this.removebtn.TabIndex = 5;
            this.removebtn.Text = "Remove";
            this.removebtn.Click += new ReaLTaiizor.Util.FoxBase.ButtonFoxBase.ClickEventHandler(this.foxButton2_Click);
            // 
            // foxBigLabel1
            // 
            this.foxBigLabel1.BackColor = System.Drawing.Color.Transparent;
            this.foxBigLabel1.Font = new System.Drawing.Font("Segoe UI", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.foxBigLabel1.ForeColor = System.Drawing.Color.White;
            this.foxBigLabel1.Line = ReaLTaiizor.Controls.FoxBigLabel.Direction.Bottom;
            this.foxBigLabel1.LineColor = System.Drawing.Color.Transparent;
            this.foxBigLabel1.Location = new System.Drawing.Point(15, 25);
            this.foxBigLabel1.Margin = new System.Windows.Forms.Padding(5);
            this.foxBigLabel1.Name = "foxBigLabel1";
            this.foxBigLabel1.Size = new System.Drawing.Size(471, 53);
            this.foxBigLabel1.TabIndex = 6;
            this.foxBigLabel1.Text = "Confirm selected log rows.";
            // 
            // foxBigLabel2
            // 
            this.foxBigLabel2.BackColor = System.Drawing.Color.Transparent;
            this.foxBigLabel2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.foxBigLabel2.ForeColor = System.Drawing.Color.White;
            this.foxBigLabel2.Line = ReaLTaiizor.Controls.FoxBigLabel.Direction.Bottom;
            this.foxBigLabel2.LineColor = System.Drawing.Color.Transparent;
            this.foxBigLabel2.Location = new System.Drawing.Point(24, 161);
            this.foxBigLabel2.Margin = new System.Windows.Forms.Padding(10);
            this.foxBigLabel2.Name = "foxBigLabel2";
            this.foxBigLabel2.Size = new System.Drawing.Size(511, 22);
            this.foxBigLabel2.TabIndex = 7;
            this.foxBigLabel2.Text = "Select a row, then click \"Remove\" to delete the selected item.";
            // 
            // ExportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(44)))));
            this.ClientSize = new System.Drawing.Size(933, 668);
            this.Controls.Add(this.foxBigLabel2);
            this.Controls.Add(this.cancelbtn);
            this.Controls.Add(this.foxBigLabel1);
            this.Controls.Add(this.removebtn);
            this.Controls.Add(this.generatebtn);
            this.Controls.Add(this.materialCard1);
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(112, 39);
            this.Name = "ExportForm";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Export and generate a PDF file";
            this.TopMost = true;
            this.TransparencyKey = System.Drawing.Color.Fuchsia;
            this.Load += new System.EventHandler(this.ExportForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.exportgrid)).EndInit();
            this.materialCard1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView exportgrid;
        private ReaLTaiizor.Controls.MaterialCard materialCard1;
        private ReaLTaiizor.Controls.FoxButton generatebtn;
        private ReaLTaiizor.Controls.FoxButton cancelbtn;
        private ReaLTaiizor.Controls.FoxButton removebtn;
        private ReaLTaiizor.Controls.FoxBigLabel foxBigLabel1;
        private ReaLTaiizor.Controls.FoxBigLabel foxBigLabel2;
    }
}