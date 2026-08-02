namespace Capstone_Montalan
{
    partial class login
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(login));
            this.loginform = new ReaLTaiizor.Forms.AirForm();
            this.gradpanel3 = new System.Windows.Forms.Panel();
            this.gradpanel2 = new System.Windows.Forms.Panel();
            this.gradpanel1 = new System.Windows.Forms.Panel();
            this.leftpanel = new ReaLTaiizor.Controls.LostPanel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.rightpanel = new ReaLTaiizor.Controls.LostPanel();
            this.loginbtn = new ReaLTaiizor.Controls.FoxButton();
            this.password_txtbox = new ReaLTaiizor.Controls.DungeonTextBox();
            this.password_lbl = new ReaLTaiizor.Controls.FoxLabel();
            this.username_txtbox = new ReaLTaiizor.Controls.DungeonTextBox();
            this.usernamelbl = new ReaLTaiizor.Controls.FoxLabel();
            this.lockout = new System.Windows.Forms.Timer(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.loginform.SuspendLayout();
            this.leftpanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.rightpanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // loginform
            // 
            this.loginform.BackColor = System.Drawing.Color.White;
            this.loginform.BorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.loginform.Controls.Add(this.gradpanel3);
            this.loginform.Controls.Add(this.gradpanel2);
            this.loginform.Controls.Add(this.gradpanel1);
            this.loginform.Controls.Add(this.leftpanel);
            this.loginform.Controls.Add(this.rightpanel);
            this.loginform.Customization = "AAAA/1paWv9ycnL/";
            this.loginform.Dock = System.Windows.Forms.DockStyle.Fill;
            this.loginform.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.loginform.Image = null;
            this.loginform.Location = new System.Drawing.Point(0, 0);
            this.loginform.MinimumSize = new System.Drawing.Size(112, 35);
            this.loginform.Movable = true;
            this.loginform.Name = "loginform";
            this.loginform.NoRounding = false;
            this.loginform.Sizable = false;
            this.loginform.Size = new System.Drawing.Size(800, 450);
            this.loginform.SmartBounds = true;
            this.loginform.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.loginform.TabIndex = 0;
            this.loginform.TransparencyKey = System.Drawing.Color.Fuchsia;
            this.loginform.Transparent = false;
            this.loginform.Click += new System.EventHandler(this.airForm1_Click);
            // 
            // gradpanel3
            // 
            this.gradpanel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(148)))), ((int)(((byte)(194)))));
            this.gradpanel3.Location = new System.Drawing.Point(325, 23);
            this.gradpanel3.Name = "gradpanel3";
            this.gradpanel3.Size = new System.Drawing.Size(27, 427);
            this.gradpanel3.TabIndex = 4;
            // 
            // gradpanel2
            // 
            this.gradpanel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(102)))), ((int)(((byte)(169)))));
            this.gradpanel2.Location = new System.Drawing.Point(349, 23);
            this.gradpanel2.Name = "gradpanel2";
            this.gradpanel2.Size = new System.Drawing.Size(27, 427);
            this.gradpanel2.TabIndex = 3;
            // 
            // gradpanel1
            // 
            this.gradpanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(121)))));
            this.gradpanel1.Location = new System.Drawing.Point(371, 23);
            this.gradpanel1.Name = "gradpanel1";
            this.gradpanel1.Size = new System.Drawing.Size(27, 427);
            this.gradpanel1.TabIndex = 2;
            // 
            // leftpanel
            // 
            this.leftpanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.leftpanel.BackColor = System.Drawing.Color.White;
            this.leftpanel.Controls.Add(this.label1);
            this.leftpanel.Controls.Add(this.pictureBox1);
            this.leftpanel.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.leftpanel.ForeColor = System.Drawing.Color.White;
            this.leftpanel.Location = new System.Drawing.Point(0, 23);
            this.leftpanel.Name = "leftpanel";
            this.leftpanel.Padding = new System.Windows.Forms.Padding(5);
            this.leftpanel.ShowText = true;
            this.leftpanel.Size = new System.Drawing.Size(325, 427);
            this.leftpanel.TabIndex = 1;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 53);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(325, 200);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // rightpanel
            // 
            this.rightpanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rightpanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(44)))));
            this.rightpanel.Controls.Add(this.loginbtn);
            this.rightpanel.Controls.Add(this.password_txtbox);
            this.rightpanel.Controls.Add(this.password_lbl);
            this.rightpanel.Controls.Add(this.username_txtbox);
            this.rightpanel.Controls.Add(this.usernamelbl);
            this.rightpanel.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.rightpanel.ForeColor = System.Drawing.Color.Transparent;
            this.rightpanel.Location = new System.Drawing.Point(396, 23);
            this.rightpanel.Name = "rightpanel";
            this.rightpanel.Padding = new System.Windows.Forms.Padding(5);
            this.rightpanel.ShowText = false;
            this.rightpanel.Size = new System.Drawing.Size(404, 427);
            this.rightpanel.TabIndex = 0;
            this.rightpanel.Click += new System.EventHandler(this.rightpanel_Click);
            // 
            // loginbtn
            // 
            this.loginbtn.BackColor = System.Drawing.Color.Transparent;
            this.loginbtn.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(121)))));
            this.loginbtn.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(121)))));
            this.loginbtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.loginbtn.DisabledBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.loginbtn.DisabledBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(209)))), ((int)(((byte)(209)))));
            this.loginbtn.DisabledTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(178)))), ((int)(((byte)(190)))));
            this.loginbtn.DownColor = System.Drawing.Color.White;
            this.loginbtn.EnabledCalc = true;
            this.loginbtn.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.loginbtn.ForeColor = System.Drawing.Color.White;
            this.loginbtn.Location = new System.Drawing.Point(126, 302);
            this.loginbtn.Name = "loginbtn";
            this.loginbtn.OverColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(102)))), ((int)(((byte)(169)))));
            this.loginbtn.Size = new System.Drawing.Size(163, 56);
            this.loginbtn.TabIndex = 6;
            this.loginbtn.Text = "Login";
            this.loginbtn.Click += new ReaLTaiizor.Util.FoxBase.ButtonFoxBase.ClickEventHandler(this.loginbtn_Click);
            // 
            // password_txtbox
            // 
            this.password_txtbox.BackColor = System.Drawing.Color.Transparent;
            this.password_txtbox.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.password_txtbox.EdgeColor = System.Drawing.Color.White;
            this.password_txtbox.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.password_txtbox.ForeColor = System.Drawing.Color.DimGray;
            this.password_txtbox.Location = new System.Drawing.Point(55, 233);
            this.password_txtbox.MaxLength = 32767;
            this.password_txtbox.Multiline = false;
            this.password_txtbox.Name = "password_txtbox";
            this.password_txtbox.ReadOnly = false;
            this.password_txtbox.Size = new System.Drawing.Size(302, 36);
            this.password_txtbox.TabIndex = 5;
            this.password_txtbox.TextAlignment = System.Windows.Forms.HorizontalAlignment.Left;
            this.password_txtbox.UseSystemPasswordChar = true;
            this.password_txtbox.TextChanged += new System.EventHandler(this.password_txtbox_TextChanged);
            this.password_txtbox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.password_txtbox_KeyDown);
            // 
            // password_lbl
            // 
            this.password_lbl.BackColor = System.Drawing.Color.Transparent;
            this.password_lbl.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.password_lbl.ForeColor = System.Drawing.Color.White;
            this.password_lbl.Location = new System.Drawing.Point(55, 190);
            this.password_lbl.Name = "password_lbl";
            this.password_lbl.Size = new System.Drawing.Size(127, 37);
            this.password_lbl.TabIndex = 4;
            this.password_lbl.Text = "Password";
            this.password_lbl.Click += new System.EventHandler(this.foxLabel1_Click);
            // 
            // username_txtbox
            // 
            this.username_txtbox.BackColor = System.Drawing.Color.Transparent;
            this.username_txtbox.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.username_txtbox.EdgeColor = System.Drawing.Color.White;
            this.username_txtbox.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.username_txtbox.ForeColor = System.Drawing.Color.Black;
            this.username_txtbox.Location = new System.Drawing.Point(55, 138);
            this.username_txtbox.MaxLength = 32767;
            this.username_txtbox.Multiline = false;
            this.username_txtbox.Name = "username_txtbox";
            this.username_txtbox.ReadOnly = false;
            this.username_txtbox.Size = new System.Drawing.Size(302, 38);
            this.username_txtbox.TabIndex = 3;
            this.username_txtbox.TextAlignment = System.Windows.Forms.HorizontalAlignment.Left;
            this.username_txtbox.UseSystemPasswordChar = false;
            this.username_txtbox.TextChanged += new System.EventHandler(this.dungeonTextBox1_TextChanged);
            // 
            // usernamelbl
            // 
            this.usernamelbl.BackColor = System.Drawing.Color.Transparent;
            this.usernamelbl.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.usernamelbl.ForeColor = System.Drawing.Color.White;
            this.usernamelbl.Location = new System.Drawing.Point(55, 95);
            this.usernamelbl.Name = "usernamelbl";
            this.usernamelbl.Size = new System.Drawing.Size(127, 37);
            this.usernamelbl.TabIndex = 2;
            this.usernamelbl.Text = "Username";
            this.usernamelbl.Click += new System.EventHandler(this.usernamelbl_Click);
            // 
            // lockout
            // 
            this.lockout.Interval = 1000;
            this.lockout.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Black", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(44)))));
            this.label1.Location = new System.Drawing.Point(46, 212);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(238, 74);
            this.label1.TabIndex = 2;
            this.label1.Text = "Retail Bike Stock\r\nTracking System\r\n";
            // 
            // login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.loginform);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MinimumSize = new System.Drawing.Size(112, 35);
            this.Name = "login";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Retail Bike Stock Tracking System";
            this.TransparencyKey = System.Drawing.Color.Fuchsia;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.loginform.ResumeLayout(false);
            this.leftpanel.ResumeLayout(false);
            this.leftpanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.rightpanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private ReaLTaiizor.Forms.AirForm loginform;
        private ReaLTaiizor.Controls.LostPanel rightpanel;
        private ReaLTaiizor.Controls.LostPanel leftpanel;
        private ReaLTaiizor.Controls.FoxLabel usernamelbl;
        private ReaLTaiizor.Controls.DungeonTextBox username_txtbox;
        private ReaLTaiizor.Controls.FoxLabel password_lbl;
        private ReaLTaiizor.Controls.DungeonTextBox password_txtbox;
        private ReaLTaiizor.Controls.FoxButton loginbtn;
        private System.Windows.Forms.Timer lockout;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel gradpanel2;
        private System.Windows.Forms.Panel gradpanel1;
        private System.Windows.Forms.Panel gradpanel3;
        private System.Windows.Forms.Label label1;
    }
}

