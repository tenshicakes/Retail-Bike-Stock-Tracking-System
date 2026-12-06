using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OtpNet;
using ReaLTaiizor.Controls;

namespace Capstone_Montalan
{
    public partial class Verify2FA : Form
    {
        private readonly string secretKey;
        private int attempts;
        public Verify2FA(string username, string twoFactorSecret, int currentAttempts = 0)
        {
            InitializeComponent();

            secretKey = twoFactorSecret;
            attempts = currentAttempts;
            usernamelabel.Text = username;

            ConfigureSixDigitInput(codetxt);
        }

        private void ConfigureSixDigitInput(DungeonTextBox dungeonBox)
        {
            TextBox innerTb = dungeonBox.Controls.OfType<TextBox>().FirstOrDefault();

            if (innerTb != null)
            {
                innerTb.MaxLength = 6;
                innerTb.KeyPress += (s, e) =>
                {
                    if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    {
                        e.Handled = true;
                    }
                };

                innerTb.KeyDown += (s, e) =>
                {
                    if (e.KeyCode == Keys.Enter)
                    {
                        e.SuppressKeyPress = true;
                        verifybtn_Click(verifybtn, EventArgs.Empty);
                    }
                };
            }

            dungeonBox.TextChanged += (s, e) =>
            {
                string digitsOnly = new string(dungeonBox.Text.Where(char.IsDigit).ToArray());
                if (digitsOnly.Length > 6)
                {
                    digitsOnly = digitsOnly.Substring(0, 6);
                }

                if (dungeonBox.Text != digitsOnly)
                {
                    dungeonBox.Text = digitsOnly;
                    if (innerTb != null)
                    {
                        innerTb.SelectionStart = digitsOnly.Length;
                    }
                }
            };
        }

        private void verifybtn_Click(object sender, EventArgs e)
        {
            string code = codetxt.Text.Trim();

            if (code.Length != 6)
            {
                MessageBox.Show("Please enter the 6-digit verification code.", "Incomplete Code", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                codetxt.Focus();
                return;
            }

            try
            {
                byte[] secretBytes = Base32Encoding.ToBytes(secretKey);
                Totp totp = new Totp(secretBytes);

                bool isValid = totp.VerifyTotp(code, out long _, new VerificationWindow(previous: 1, future: 1));

                if (isValid)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    attempts++;

                    if (attempts >= 3)
                    {
                        this.DialogResult = DialogResult.Abort;
                        this.Close();
                    }
                    else
                    {
                        AttemptRemaining attempt = new AttemptRemaining($"Invalid 2FA Code. Attempts remaining: {3 - attempts}");
                        attempt.ShowDialog();
                        codetxt.Text = string.Empty;
                        codetxt.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error verifying 2FA code: " + ex.Message, "Verification Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    

        private void Verify2FA_Load(object sender, EventArgs e)
        {

        }
    }
}
