namespace Capstone_Montalan
{
    partial class EditProduct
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
            this.foxBigLabel1 = new ReaLTaiizor.Controls.FoxBigLabel();
            this.searchresultcont = new ReaLTaiizor.Controls.MaterialCard();
            this.editproductsgrid = new System.Windows.Forms.DataGridView();
            this.lowstockdesc = new ReaLTaiizor.Controls.FoxBigLabel();
            this.savebtn = new ReaLTaiizor.Controls.FoxButton();
            this.cancelbtn = new ReaLTaiizor.Controls.FoxButton();
            this.searchresultcont.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.editproductsgrid)).BeginInit();
            this.SuspendLayout();
            // 
            // foxBigLabel1
            // 
            this.foxBigLabel1.BackColor = System.Drawing.Color.Transparent;
            this.foxBigLabel1.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.foxBigLabel1.ForeColor = System.Drawing.Color.White;
            this.foxBigLabel1.Line = ReaLTaiizor.Controls.FoxBigLabel.Direction.Bottom;
            this.foxBigLabel1.LineColor = System.Drawing.Color.Transparent;
            this.foxBigLabel1.Location = new System.Drawing.Point(9, 25);
            this.foxBigLabel1.Margin = new System.Windows.Forms.Padding(0);
            this.foxBigLabel1.Name = "foxBigLabel1";
            this.foxBigLabel1.Size = new System.Drawing.Size(481, 45);
            this.foxBigLabel1.TabIndex = 16;
            this.foxBigLabel1.Text = "Edit product details";
            // 
            // searchresultcont
            // 
            this.searchresultcont.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.searchresultcont.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.searchresultcont.Controls.Add(this.editproductsgrid);
            this.searchresultcont.Depth = 0;
            this.searchresultcont.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.searchresultcont.Location = new System.Drawing.Point(9, 115);
            this.searchresultcont.Margin = new System.Windows.Forms.Padding(14);
            this.searchresultcont.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.searchresultcont.Name = "searchresultcont";
            this.searchresultcont.Padding = new System.Windows.Forms.Padding(14);
            this.searchresultcont.Size = new System.Drawing.Size(933, 338);
            this.searchresultcont.TabIndex = 17;
            // 
            // editproductsgrid
            // 
            this.editproductsgrid.AllowUserToAddRows = false;
            this.editproductsgrid.AllowUserToDeleteRows = false;
            this.editproductsgrid.AllowUserToResizeColumns = false;
            this.editproductsgrid.AllowUserToResizeRows = false;
            this.editproductsgrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.editproductsgrid.BackgroundColor = System.Drawing.Color.White;
            this.editproductsgrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.editproductsgrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.editproductsgrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.editproductsgrid.Location = new System.Drawing.Point(14, 14);
            this.editproductsgrid.Name = "editproductsgrid";
            this.editproductsgrid.RowHeadersVisible = false;
            this.editproductsgrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.editproductsgrid.Size = new System.Drawing.Size(905, 310);
            this.editproductsgrid.TabIndex = 0;
            // 
            // lowstockdesc
            // 
            this.lowstockdesc.BackColor = System.Drawing.Color.Transparent;
            this.lowstockdesc.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lowstockdesc.ForeColor = System.Drawing.Color.White;
            this.lowstockdesc.Line = ReaLTaiizor.Controls.FoxBigLabel.Direction.Bottom;
            this.lowstockdesc.LineColor = System.Drawing.Color.Transparent;
            this.lowstockdesc.Location = new System.Drawing.Point(9, 82);
            this.lowstockdesc.Name = "lowstockdesc";
            this.lowstockdesc.Size = new System.Drawing.Size(503, 28);
            this.lowstockdesc.TabIndex = 3;
            this.lowstockdesc.Text = "Edit desired product details by clicking on each cell.";
            // 
            // savebtn
            // 
            this.savebtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.savebtn.BackColor = System.Drawing.Color.Transparent;
            this.savebtn.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(44)))));
            this.savebtn.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.savebtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.savebtn.DisabledBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.savebtn.DisabledBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(209)))), ((int)(((byte)(209)))));
            this.savebtn.DisabledTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(178)))), ((int)(((byte)(190)))));
            this.savebtn.DownColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(232)))), ((int)(((byte)(232)))));
            this.savebtn.EnabledCalc = true;
            this.savebtn.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.savebtn.ForeColor = System.Drawing.Color.White;
            this.savebtn.Location = new System.Drawing.Point(766, 470);
            this.savebtn.Name = "savebtn";
            this.savebtn.OverColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(44)))));
            this.savebtn.Size = new System.Drawing.Size(176, 66);
            this.savebtn.TabIndex = 18;
            this.savebtn.Text = "Save Changes";
            this.savebtn.Click += new ReaLTaiizor.Util.FoxBase.ButtonFoxBase.ClickEventHandler(this.savebtn_Click);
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
            this.cancelbtn.Location = new System.Drawing.Point(573, 470);
            this.cancelbtn.Margin = new System.Windows.Forms.Padding(14);
            this.cancelbtn.Name = "cancelbtn";
            this.cancelbtn.OverColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.cancelbtn.Size = new System.Drawing.Size(176, 66);
            this.cancelbtn.TabIndex = 19;
            this.cancelbtn.Text = "Cancel";
            this.cancelbtn.Click += new ReaLTaiizor.Util.FoxBase.ButtonFoxBase.ClickEventHandler(this.cancelbtn_Click);
            // 
            // EditProduct
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(44)))));
            this.ClientSize = new System.Drawing.Size(965, 578);
            this.Controls.Add(this.cancelbtn);
            this.Controls.Add(this.savebtn);
            this.Controls.Add(this.lowstockdesc);
            this.Controls.Add(this.searchresultcont);
            this.Controls.Add(this.foxBigLabel1);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(981, 617);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(981, 617);
            this.Name = "EditProduct";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.EditProduct_Load);
            this.searchresultcont.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.editproductsgrid)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private ReaLTaiizor.Controls.FoxBigLabel foxBigLabel1;
        private ReaLTaiizor.Controls.MaterialCard searchresultcont;
        private System.Windows.Forms.DataGridView editproductsgrid;
        private ReaLTaiizor.Controls.FoxBigLabel lowstockdesc;
        private ReaLTaiizor.Controls.FoxButton savebtn;
        private ReaLTaiizor.Controls.FoxButton cancelbtn;
    }
}