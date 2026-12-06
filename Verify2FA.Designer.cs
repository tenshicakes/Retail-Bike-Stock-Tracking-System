namespace Capstone_Montalan
{
    partial class Verify2FA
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
            this.usernamelabel = new ReaLTaiizor.Controls.FoxBigLabel();
            this.codetxt = new ReaLTaiizor.Controls.DungeonTextBox();
            this.foxBigLabel1 = new ReaLTaiizor.Controls.FoxBigLabel();
            this.verifybtn = new ReaLTaiizor.Controls.FoxButton();
            this.SuspendLayout();
            // 
            // usernamelabel
            // 
            this.usernamelabel.BackColor = System.Drawing.Color.Transparent;
            this.usernamelabel.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.usernamelabel.ForeColor = System.Drawing.Color.White;
            this.usernamelabel.Line = ReaLTaiizor.Controls.FoxBigLabel.Direction.Bottom;
            this.usernamelabel.LineColor = System.Drawing.Color.Transparent;
            this.usernamelabel.Location = new System.Drawing.Point(82, 26);
            this.usernamelabel.Margin = new System.Windows.Forms.Padding(5);
            this.usernamelabel.Name = "usernamelabel";
            this.usernamelabel.Size = new System.Drawing.Size(107, 33);
            this.usernamelabel.TabIndex = 31;
            this.usernamelabel.Text = "Username";
            // 
            // codetxt
            // 
            this.codetxt.BackColor = System.Drawing.Color.Transparent;
            this.codetxt.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(44)))));
            this.codetxt.EdgeColor = System.Drawing.Color.White;
            this.codetxt.Font = new System.Drawing.Font("Segoe UI Emoji", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.codetxt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(44)))));
            this.codetxt.Location = new System.Drawing.Point(78, 119);
            this.codetxt.MaxLength = 32767;
            this.codetxt.Multiline = false;
            this.codetxt.Name = "codetxt";
            this.codetxt.ReadOnly = false;
            this.codetxt.Size = new System.Drawing.Size(351, 38);
            this.codetxt.TabIndex = 32;
            this.codetxt.TextAlignment = System.Windows.Forms.HorizontalAlignment.Left;
            this.codetxt.UseSystemPasswordChar = false;
            // 
            // foxBigLabel1
            // 
            this.foxBigLabel1.BackColor = System.Drawing.Color.Transparent;
            this.foxBigLabel1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.foxBigLabel1.ForeColor = System.Drawing.Color.White;
            this.foxBigLabel1.Line = ReaLTaiizor.Controls.FoxBigLabel.Direction.Bottom;
            this.foxBigLabel1.LineColor = System.Drawing.Color.Transparent;
            this.foxBigLabel1.Location = new System.Drawing.Point(82, 69);
            this.foxBigLabel1.Margin = new System.Windows.Forms.Padding(5);
            this.foxBigLabel1.Name = "foxBigLabel1";
            this.foxBigLabel1.Size = new System.Drawing.Size(340, 33);
            this.foxBigLabel1.TabIndex = 33;
            this.foxBigLabel1.Text = "Verify your account and type in the 6-digit code. ";
            // 
            // verifybtn
            // 
            this.verifybtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.verifybtn.BackColor = System.Drawing.Color.Transparent;
            this.verifybtn.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(44)))));
            this.verifybtn.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.verifybtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.verifybtn.DisabledBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.verifybtn.DisabledBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(209)))), ((int)(((byte)(209)))));
            this.verifybtn.DisabledTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(178)))), ((int)(((byte)(190)))));
            this.verifybtn.DownColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(232)))), ((int)(((byte)(232)))));
            this.verifybtn.EnabledCalc = true;
            this.verifybtn.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.verifybtn.ForeColor = System.Drawing.Color.White;
            this.verifybtn.Location = new System.Drawing.Point(168, 179);
            this.verifybtn.Name = "verifybtn";
            this.verifybtn.OverColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(44)))));
            this.verifybtn.Size = new System.Drawing.Size(176, 52);
            this.verifybtn.TabIndex = 40;
            this.verifybtn.Text = "Verify & Login";
            this.verifybtn.Click += new ReaLTaiizor.Util.FoxBase.ButtonFoxBase.ClickEventHandler(this.verifybtn_Click);
            // 
            // Verify2FA
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(44)))));
            this.ClientSize = new System.Drawing.Size(514, 258);
            this.Controls.Add(this.verifybtn);
            this.Controls.Add(this.foxBigLabel1);
            this.Controls.Add(this.codetxt);
            this.Controls.Add(this.usernamelabel);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(530, 297);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(530, 297);
            this.Name = "Verify2FA";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Verify2FA_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private ReaLTaiizor.Controls.FoxBigLabel usernamelabel;
        private ReaLTaiizor.Controls.DungeonTextBox codetxt;
        private ReaLTaiizor.Controls.FoxBigLabel foxBigLabel1;
        private ReaLTaiizor.Controls.FoxButton verifybtn;
    }
}