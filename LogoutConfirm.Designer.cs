namespace Capstone_Montalan
{
    partial class LogoutConfirm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LogoutConfirm));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.foxBigLabel6 = new ReaLTaiizor.Controls.FoxBigLabel();
            this.yesbtn = new ReaLTaiizor.Controls.FoxButton();
            this.nobtn = new ReaLTaiizor.Controls.FoxButton();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(95, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(125, 89);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // foxBigLabel6
            // 
            this.foxBigLabel6.BackColor = System.Drawing.Color.Transparent;
            this.foxBigLabel6.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.foxBigLabel6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(44)))));
            this.foxBigLabel6.Line = ReaLTaiizor.Controls.FoxBigLabel.Direction.Bottom;
            this.foxBigLabel6.LineColor = System.Drawing.Color.Transparent;
            this.foxBigLabel6.Location = new System.Drawing.Point(43, 120);
            this.foxBigLabel6.Name = "foxBigLabel6";
            this.foxBigLabel6.Size = new System.Drawing.Size(242, 30);
            this.foxBigLabel6.TabIndex = 10;
            this.foxBigLabel6.Text = "Are you sure you want to logout?";
            // 
            // yesbtn
            // 
            this.yesbtn.BackColor = System.Drawing.Color.Transparent;
            this.yesbtn.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(44)))));
            this.yesbtn.BorderColor = System.Drawing.Color.Transparent;
            this.yesbtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.yesbtn.DisabledBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.yesbtn.DisabledBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(209)))), ((int)(((byte)(209)))));
            this.yesbtn.DisabledTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(178)))), ((int)(((byte)(190)))));
            this.yesbtn.DownColor = System.Drawing.Color.Gray;
            this.yesbtn.EnabledCalc = true;
            this.yesbtn.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.yesbtn.ForeColor = System.Drawing.Color.White;
            this.yesbtn.Location = new System.Drawing.Point(165, 156);
            this.yesbtn.Name = "yesbtn";
            this.yesbtn.OverColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(44)))));
            this.yesbtn.Size = new System.Drawing.Size(135, 40);
            this.yesbtn.TabIndex = 11;
            this.yesbtn.Text = "YES";
            this.yesbtn.Click += new ReaLTaiizor.Util.FoxBase.ButtonFoxBase.ClickEventHandler(this.yesbtn_Click);
            // 
            // nobtn
            // 
            this.nobtn.BackColor = System.Drawing.Color.Transparent;
            this.nobtn.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(44)))));
            this.nobtn.BorderColor = System.Drawing.Color.Transparent;
            this.nobtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.nobtn.DisabledBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.nobtn.DisabledBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(209)))), ((int)(((byte)(209)))));
            this.nobtn.DisabledTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(178)))), ((int)(((byte)(190)))));
            this.nobtn.DownColor = System.Drawing.Color.Gray;
            this.nobtn.EnabledCalc = true;
            this.nobtn.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nobtn.ForeColor = System.Drawing.Color.White;
            this.nobtn.Location = new System.Drawing.Point(24, 156);
            this.nobtn.Name = "nobtn";
            this.nobtn.OverColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(44)))));
            this.nobtn.Size = new System.Drawing.Size(135, 40);
            this.nobtn.TabIndex = 12;
            this.nobtn.Text = "NO";
            this.nobtn.Click += new ReaLTaiizor.Util.FoxBase.ButtonFoxBase.ClickEventHandler(this.nobtn_Click);
            // 
            // LogoutConfirm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(325, 208);
            this.Controls.Add(this.nobtn);
            this.Controls.Add(this.yesbtn);
            this.Controls.Add(this.foxBigLabel6);
            this.Controls.Add(this.pictureBox1);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(341, 247);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(341, 247);
            this.Name = "LogoutConfirm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.LogoutConfirm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private ReaLTaiizor.Controls.FoxBigLabel foxBigLabel6;
        private ReaLTaiizor.Controls.FoxButton yesbtn;
        private ReaLTaiizor.Controls.FoxButton nobtn;
    }
}