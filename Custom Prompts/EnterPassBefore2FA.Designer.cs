namespace Capstone_Montalan
{
    partial class EnterPassBefore2FA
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
            this.messagelbl = new ReaLTaiizor.Controls.FoxBigLabel();
            this.okbtn = new ReaLTaiizor.Controls.FoxButton();
            this.foxBigLabel1 = new ReaLTaiizor.Controls.FoxBigLabel();
            this.SuspendLayout();
            // 
            // messagelbl
            // 
            this.messagelbl.BackColor = System.Drawing.Color.Transparent;
            this.messagelbl.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.messagelbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(44)))));
            this.messagelbl.Line = ReaLTaiizor.Controls.FoxBigLabel.Direction.Bottom;
            this.messagelbl.LineColor = System.Drawing.Color.Transparent;
            this.messagelbl.Location = new System.Drawing.Point(69, 16);
            this.messagelbl.Margin = new System.Windows.Forms.Padding(0);
            this.messagelbl.Name = "messagelbl";
            this.messagelbl.Size = new System.Drawing.Size(289, 29);
            this.messagelbl.TabIndex = 11;
            this.messagelbl.Text = "Please enter your current password in the ";
            this.messagelbl.Click += new System.EventHandler(this.messagelbl_Click);
            // 
            // okbtn
            // 
            this.okbtn.BackColor = System.Drawing.Color.Transparent;
            this.okbtn.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(44)))));
            this.okbtn.BorderColor = System.Drawing.Color.Transparent;
            this.okbtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.okbtn.DisabledBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.okbtn.DisabledBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(209)))), ((int)(((byte)(209)))));
            this.okbtn.DisabledTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(178)))), ((int)(((byte)(190)))));
            this.okbtn.DownColor = System.Drawing.Color.Gray;
            this.okbtn.EnabledCalc = true;
            this.okbtn.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.okbtn.ForeColor = System.Drawing.Color.White;
            this.okbtn.Location = new System.Drawing.Point(161, 76);
            this.okbtn.Name = "okbtn";
            this.okbtn.OverColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(44)))));
            this.okbtn.Size = new System.Drawing.Size(120, 30);
            this.okbtn.TabIndex = 10;
            this.okbtn.Text = "OK";
            this.okbtn.Click += new ReaLTaiizor.Util.FoxBase.ButtonFoxBase.ClickEventHandler(this.okbtn_Click);
            // 
            // foxBigLabel1
            // 
            this.foxBigLabel1.BackColor = System.Drawing.Color.Transparent;
            this.foxBigLabel1.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.foxBigLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(44)))));
            this.foxBigLabel1.Line = ReaLTaiizor.Controls.FoxBigLabel.Direction.Bottom;
            this.foxBigLabel1.LineColor = System.Drawing.Color.Transparent;
            this.foxBigLabel1.Location = new System.Drawing.Point(30, 38);
            this.foxBigLabel1.Margin = new System.Windows.Forms.Padding(0);
            this.foxBigLabel1.Name = "foxBigLabel1";
            this.foxBigLabel1.Size = new System.Drawing.Size(434, 29);
            this.foxBigLabel1.TabIndex = 12;
            this.foxBigLabel1.Text = "current password box on the left before disabling 2FA.";
            // 
            // EnterPassBefore2FA
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(452, 118);
            this.Controls.Add(this.foxBigLabel1);
            this.Controls.Add(this.messagelbl);
            this.Controls.Add(this.okbtn);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(468, 157);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(468, 127);
            this.Name = "EnterPassBefore2FA";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);

        }

        #endregion

        private ReaLTaiizor.Controls.FoxBigLabel messagelbl;
        private ReaLTaiizor.Controls.FoxButton okbtn;
        private ReaLTaiizor.Controls.FoxBigLabel foxBigLabel1;
    }
}