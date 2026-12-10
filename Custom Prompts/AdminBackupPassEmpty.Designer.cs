namespace Capstone_Montalan
{
    partial class AdminBackupPassEmpty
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
            this.okbtn = new ReaLTaiizor.Controls.FoxButton();
            this.messagelbl = new ReaLTaiizor.Controls.FoxLabel();
            this.SuspendLayout();
            // 
            // okbtn
            // 
            this.okbtn.BackColor = System.Drawing.Color.Transparent;
            this.okbtn.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(44)))));
            this.okbtn.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(193)))), ((int)(((byte)(193)))));
            this.okbtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.okbtn.DisabledBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.okbtn.DisabledBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(209)))), ((int)(((byte)(209)))));
            this.okbtn.DisabledTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(178)))), ((int)(((byte)(190)))));
            this.okbtn.DownColor = System.Drawing.Color.Gray;
            this.okbtn.EnabledCalc = true;
            this.okbtn.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.okbtn.ForeColor = System.Drawing.Color.White;
            this.okbtn.Location = new System.Drawing.Point(125, 47);
            this.okbtn.Name = "okbtn";
            this.okbtn.OverColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(44)))));
            this.okbtn.Size = new System.Drawing.Size(120, 30);
            this.okbtn.TabIndex = 3;
            this.okbtn.Text = "OK";
            this.okbtn.Click += new ReaLTaiizor.Util.FoxBase.ButtonFoxBase.ClickEventHandler(this.okbtn_Click);
            // 
            // messagelbl
            // 
            this.messagelbl.BackColor = System.Drawing.Color.Transparent;
            this.messagelbl.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.messagelbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(44)))));
            this.messagelbl.Location = new System.Drawing.Point(19, 12);
            this.messagelbl.Name = "messagelbl";
            this.messagelbl.Size = new System.Drawing.Size(335, 19);
            this.messagelbl.TabIndex = 2;
            this.messagelbl.Text = "Please enter a new password for \"admin-backup\"";
            this.messagelbl.Click += new System.EventHandler(this.messagelbl_Click);
            // 
            // AdminBackupPassEmpty
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(373, 89);
            this.Controls.Add(this.okbtn);
            this.Controls.Add(this.messagelbl);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(389, 128);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(389, 128);
            this.Name = "AdminBackupPassEmpty";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.AdminBackupPassEmpty_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private ReaLTaiizor.Controls.FoxButton okbtn;
        private ReaLTaiizor.Controls.FoxLabel messagelbl;
    }
}