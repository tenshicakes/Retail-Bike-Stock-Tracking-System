namespace Capstone_Montalan
{
    partial class FilloutAllField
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
            this.SuspendLayout();
            // 
            // messagelbl
            // 
            this.messagelbl.BackColor = System.Drawing.Color.Transparent;
            this.messagelbl.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.messagelbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(44)))));
            this.messagelbl.Line = ReaLTaiizor.Controls.FoxBigLabel.Direction.Bottom;
            this.messagelbl.LineColor = System.Drawing.Color.Transparent;
            this.messagelbl.Location = new System.Drawing.Point(82, 9);
            this.messagelbl.Margin = new System.Windows.Forms.Padding(0);
            this.messagelbl.Name = "messagelbl";
            this.messagelbl.Size = new System.Drawing.Size(157, 29);
            this.messagelbl.TabIndex = 9;
            this.messagelbl.Text = "Please fill out all fields";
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
            this.okbtn.Location = new System.Drawing.Point(99, 49);
            this.okbtn.Name = "okbtn";
            this.okbtn.OverColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(44)))));
            this.okbtn.Size = new System.Drawing.Size(120, 30);
            this.okbtn.TabIndex = 8;
            this.okbtn.Text = "OK";
            this.okbtn.Click += new ReaLTaiizor.Util.FoxBase.ButtonFoxBase.ClickEventHandler(this.okbtn_Click);
            // 
            // FilloutAllField
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(327, 89);
            this.Controls.Add(this.messagelbl);
            this.Controls.Add(this.okbtn);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(343, 128);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(343, 128);
            this.Name = "FilloutAllField";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.FilloutAllField_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private ReaLTaiizor.Controls.FoxBigLabel messagelbl;
        private ReaLTaiizor.Controls.FoxButton okbtn;
    }
}