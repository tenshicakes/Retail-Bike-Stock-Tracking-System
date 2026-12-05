namespace Capstone_Montalan
{
    partial class AddProducts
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
            this.lowstockdesc = new ReaLTaiizor.Controls.FoxBigLabel();
            this.foxBigLabel1 = new ReaLTaiizor.Controls.FoxBigLabel();
            this.addproductsgrid = new System.Windows.Forms.DataGridView();
            this.cancelbtn = new ReaLTaiizor.Controls.FoxButton();
            this.savebtn = new ReaLTaiizor.Controls.FoxButton();
            this.container = new ReaLTaiizor.Controls.MaterialCard();
            ((System.ComponentModel.ISupportInitialize)(this.addproductsgrid)).BeginInit();
            this.container.SuspendLayout();
            this.SuspendLayout();
            // 
            // lowstockdesc
            // 
            this.lowstockdesc.BackColor = System.Drawing.Color.Transparent;
            this.lowstockdesc.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lowstockdesc.ForeColor = System.Drawing.Color.White;
            this.lowstockdesc.Line = ReaLTaiizor.Controls.FoxBigLabel.Direction.Bottom;
            this.lowstockdesc.LineColor = System.Drawing.Color.Transparent;
            this.lowstockdesc.Location = new System.Drawing.Point(16, 91);
            this.lowstockdesc.Name = "lowstockdesc";
            this.lowstockdesc.Size = new System.Drawing.Size(503, 28);
            this.lowstockdesc.TabIndex = 20;
            this.lowstockdesc.Text = "Edit desired product details by clicking on each cell.";
            // 
            // foxBigLabel1
            // 
            this.foxBigLabel1.BackColor = System.Drawing.Color.Transparent;
            this.foxBigLabel1.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.foxBigLabel1.ForeColor = System.Drawing.Color.White;
            this.foxBigLabel1.Line = ReaLTaiizor.Controls.FoxBigLabel.Direction.Bottom;
            this.foxBigLabel1.LineColor = System.Drawing.Color.Transparent;
            this.foxBigLabel1.Location = new System.Drawing.Point(16, 34);
            this.foxBigLabel1.Margin = new System.Windows.Forms.Padding(0);
            this.foxBigLabel1.Name = "foxBigLabel1";
            this.foxBigLabel1.Size = new System.Drawing.Size(481, 45);
            this.foxBigLabel1.TabIndex = 21;
            this.foxBigLabel1.Text = "Add ";
            // 
            // addproductsgrid
            // 
            this.addproductsgrid.AllowUserToAddRows = false;
            this.addproductsgrid.AllowUserToDeleteRows = false;
            this.addproductsgrid.AllowUserToResizeColumns = false;
            this.addproductsgrid.AllowUserToResizeRows = false;
            this.addproductsgrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.addproductsgrid.BackgroundColor = System.Drawing.Color.White;
            this.addproductsgrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.addproductsgrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.addproductsgrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.addproductsgrid.Location = new System.Drawing.Point(14, 14);
            this.addproductsgrid.Name = "addproductsgrid";
            this.addproductsgrid.RowHeadersVisible = false;
            this.addproductsgrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.addproductsgrid.Size = new System.Drawing.Size(905, 310);
            this.addproductsgrid.TabIndex = 0;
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
            this.cancelbtn.Location = new System.Drawing.Point(580, 479);
            this.cancelbtn.Margin = new System.Windows.Forms.Padding(14);
            this.cancelbtn.Name = "cancelbtn";
            this.cancelbtn.OverColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.cancelbtn.Size = new System.Drawing.Size(176, 66);
            this.cancelbtn.TabIndex = 24;
            this.cancelbtn.Text = "Cancel";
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
            this.savebtn.Location = new System.Drawing.Point(773, 479);
            this.savebtn.Name = "savebtn";
            this.savebtn.OverColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(44)))));
            this.savebtn.Size = new System.Drawing.Size(176, 66);
            this.savebtn.TabIndex = 23;
            this.savebtn.Text = "Save Changes";
            // 
            // container
            // 
            this.container.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.container.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.container.Controls.Add(this.addproductsgrid);
            this.container.Depth = 0;
            this.container.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.container.Location = new System.Drawing.Point(16, 124);
            this.container.Margin = new System.Windows.Forms.Padding(14);
            this.container.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.container.Name = "container";
            this.container.Padding = new System.Windows.Forms.Padding(14);
            this.container.Size = new System.Drawing.Size(933, 338);
            this.container.TabIndex = 22;
            // 
            // AddProducts
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(44)))));
            this.ClientSize = new System.Drawing.Size(965, 578);
            this.Controls.Add(this.lowstockdesc);
            this.Controls.Add(this.foxBigLabel1);
            this.Controls.Add(this.cancelbtn);
            this.Controls.Add(this.savebtn);
            this.Controls.Add(this.container);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(981, 617);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(981, 617);
            this.Name = "AddProducts";
            this.ShowIcon = false;
            this.Load += new System.EventHandler(this.AddProducts_Load);
            ((System.ComponentModel.ISupportInitialize)(this.addproductsgrid)).EndInit();
            this.container.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private ReaLTaiizor.Controls.FoxBigLabel lowstockdesc;
        private ReaLTaiizor.Controls.FoxBigLabel foxBigLabel1;
        private System.Windows.Forms.DataGridView addproductsgrid;
        private ReaLTaiizor.Controls.FoxButton cancelbtn;
        private ReaLTaiizor.Controls.FoxButton savebtn;
        private ReaLTaiizor.Controls.MaterialCard container;
    }
}