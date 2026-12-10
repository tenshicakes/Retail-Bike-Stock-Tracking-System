using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OtpNet;
using QRCoder;
using ReaLTaiizor.Controls;

namespace Capstone_Montalan
{
    public partial class ProfileDetails : Form
    {
        private bool isTwoFactorEnabled = false;
        private string pendingSecret = string.Empty;

        public ProfileDetails()
        {
            InitializeComponent();

            usernametxt.Text = GlobalVariables.storedusername;
            usernametxt.Enabled = !IsBackupAdmin();

            currentpasstxt.Text = "";
            changepasstxt.Text = "";
            confirmpasstxt.Text = "";

            currentpasstxt.UseSystemPasswordChar = true;
            changepasstxt.UseSystemPasswordChar = true;
            confirmpasstxt.UseSystemPasswordChar = true;

            qrcode.SizeMode = PictureBoxSizeMode.Zoom;

            ConfigureSixDigitInput(verifycodetxt);
            ResetTwoFactorSetupUI();
        }

        private void ProfileDetails_Load(object sender, EventArgs e)
        {
            usernametxt.Text = GlobalVariables.storedusername;
            usernametxt.Enabled = !IsBackupAdmin();
            LoadTwoFactorStatus();
        }

        private bool IsBackupAdmin()
        {
            return string.Equals(
                (GlobalVariables.storedusername ?? string.Empty).Trim(),
                "admin-backup",
                StringComparison.OrdinalIgnoreCase
            );
        }

        private void LoadTwoFactorStatus()
        {
            try
            {
                string query = "SELECT IsTwoFactorEnabled FROM Users WHERE UserID = @UserID";
                DataTable dt = DB.GetTable(query, new SqlParameter[]
                {
                    new SqlParameter("@UserID", GlobalVariables.storeduserid)
                });

                if (dt.Rows.Count > 0 && dt.Rows[0]["IsTwoFactorEnabled"] != DBNull.Value)
                {
                    isTwoFactorEnabled = Convert.ToBoolean(dt.Rows[0]["IsTwoFactorEnabled"]);
                }
                else
                {
                    isTwoFactorEnabled = false;
                }

                enable2fa.Text = isTwoFactorEnabled ? "Disable 2FA" : "Enable 2FA";
                ResetTwoFactorSetupUI();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading 2FA status: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetTwoFactorSetupUI()
        {
            pendingSecret = string.Empty;
            manualcopytxt.Text = string.Empty;
            verifycodetxt.Text = string.Empty;

            if (qrcode.Image != null)
            {
                Image oldImg = qrcode.Image;
                qrcode.Image = null;
                oldImg.Dispose();
            }

            container2fa.Enabled = false;
            verifycancel.Enabled = false;
            activatebtn.Enabled = false;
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

        //==============================
        // PROFILE DETAILS FUNCTIONALITY
        //==============================

        private void cancelbtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void savebtn_Click(object sender, EventArgs e)
        {
            bool isBackupAdmin = IsBackupAdmin();
            string originalUsername = (GlobalVariables.storedusername ?? string.Empty).Trim();
            string newUsername = isBackupAdmin ? originalUsername : usernametxt.Text.Trim();
            string currentPassword = currentpasstxt.Text.Trim();
            string newPassword = changepasstxt.Text.Trim();
            string confirmPassword = confirmpasstxt.Text.Trim();

            if (isBackupAdmin)
            {
                usernametxt.Text = originalUsername;
            }

            bool isUsernameChanged = !isBackupAdmin && !string.Equals(newUsername, originalUsername, StringComparison.Ordinal);
            bool isPasswordChanged = !string.IsNullOrEmpty(newPassword) || !string.IsNullOrEmpty(confirmPassword);

            if (!isUsernameChanged && !isPasswordChanged)
            {
                usernametxt.Text = originalUsername;
                return;
            }

            if (string.IsNullOrEmpty(newUsername))
            {
                MessageBox.Show("Username cannot be empty.", "Missing Username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                usernametxt.Focus();
                return;
            }

            if (string.IsNullOrEmpty(currentPassword))
            {
                MessageBox.Show("Please enter your current password to save changes.", "Current Password Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                currentpasstxt.Focus();
                return;
            }

            if (isPasswordChanged)
            {
                if (newPassword.Length < 8)
                {
                    MessageBox.Show("New password must be at least 8 characters long.", "Weak Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    changepasstxt.Focus();
                    return;
                }

                if (newPassword != confirmPassword)
                {
                    MessageBox.Show("New password and confirmation password do not match.", "Password Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    confirmpasstxt.Focus();
                    return;
                }
            }

            try
            {
                string authQuery = "SELECT Password FROM Users WHERE UserID = @UserID";
                DataTable authDt = DB.GetTable(authQuery, new SqlParameter[]
                {
                    new SqlParameter("@UserID", GlobalVariables.storeduserid)
                });

                if (authDt.Rows.Count == 0)
                {
                    MessageBox.Show("Unable to locate your user account.", "Account Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string storedHash = authDt.Rows[0]["Password"].ToString();
                string enteredCurrentHash = ComputeSha256Hash(currentPassword);

                if (!string.Equals(storedHash, enteredCurrentHash, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Current password is incorrect.", "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    currentpasstxt.Focus();
                    return;
                }

                string hashedNewPassword = isPasswordChanged ? ComputeSha256Hash(newPassword) : null;
                if (!isUsernameChanged && isPasswordChanged &&
                    string.Equals(storedHash, hashedNewPassword, StringComparison.OrdinalIgnoreCase))
                {
                    currentpasstxt.Text = "";
                    changepasstxt.Text = "";
                    confirmpasstxt.Text = "";
                    return;
                }

                if (isUsernameChanged)
                {
                    string checkQuery = "SELECT COUNT(*) FROM Users WHERE LOWER(Username) = LOWER(@Username) AND UserID != @UserID";
                    DataTable checkDt = DB.GetTable(checkQuery, new SqlParameter[]
                    {
                        new SqlParameter("@Username", newUsername),
                        new SqlParameter("@UserID", GlobalVariables.storeduserid)
                    });

                    if (checkDt.Rows.Count > 0 && Convert.ToInt32(checkDt.Rows[0][0]) > 0)
                    {
                        MessageBox.Show("That username is already taken. Please choose another one.", "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        usernametxt.Focus();
                        return;
                    }
                }

                string updateQuery;
                List<SqlParameter> updateParams = new List<SqlParameter>();

                if (isUsernameChanged && isPasswordChanged)
                {
                    updateQuery = "UPDATE Users SET Username = @Username, Password = @Password WHERE UserID = @UserID";
                    updateParams.Add(new SqlParameter("@Username", newUsername));
                    updateParams.Add(new SqlParameter("@Password", hashedNewPassword));
                }
                else if (isUsernameChanged)
                {
                    updateQuery = "UPDATE Users SET Username = @Username WHERE UserID = @UserID";
                    updateParams.Add(new SqlParameter("@Username", newUsername));
                }
                else
                {
                    updateQuery = "UPDATE Users SET Password = @Password WHERE UserID = @UserID";
                    updateParams.Add(new SqlParameter("@Password", hashedNewPassword));
                }

                updateParams.Add(new SqlParameter("@UserID", GlobalVariables.storeduserid));

                bool success = DB.ExecuteTransaction(
                    new string[] { updateQuery },
                    new SqlParameter[][] { updateParams.ToArray() }
                );

                if (success)
                {
                    GlobalVariables.storedusername = newUsername;
                    usernametxt.Text = newUsername;

                    currentpasstxt.Text = "";
                    changepasstxt.Text = "";
                    confirmpasstxt.Text = "";

                    MessageBox.Show("Profile details updated successfully.", "Profile Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Failed to update profile details. The transaction was rolled back.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating profile: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        //=======================
        // 2FA FUNCTIONALITY
        //=======================

        private void enable2fa_Click(object sender, EventArgs e)
        {
            if (!isTwoFactorEnabled)
            {
                
                byte[] secretKey = KeyGeneration.GenerateRandomKey(20);
                pendingSecret = Base32Encoding.ToString(secretKey);

                string accountLabel = string.IsNullOrWhiteSpace(GlobalVariables.storedusername)
                    ? "User"
                    : GlobalVariables.storedusername;

                string otpUri = new OtpUri(
                    OtpType.Totp,
                    pendingSecret,
                    user: accountLabel,
                    issuer: "AlvinsBikeShop"
                ).ToString();

                using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
                using (QRCodeData qrCodeData = qrGenerator.CreateQrCode(otpUri, QRCodeGenerator.ECCLevel.Q))
                using (QRCode qrCode = new QRCode(qrCodeData))
                {
                    Bitmap newQrBitmap = qrCode.GetGraphic(20);
                    Image oldImg = qrcode.Image;
                    qrcode.Image = newQrBitmap;
                    oldImg?.Dispose();
                }

                manualcopytxt.Text = pendingSecret;
                verifycodetxt.Text = string.Empty;
                container2fa.Enabled = true;
                verifycancel.Enabled = true;
                activatebtn.Enabled = true;
                verifycodetxt.Focus();

            }
            else
            {
                
                string currentPassword = currentpasstxt.Text.Trim();
                if (string.IsNullOrEmpty(currentPassword))
                {
                    MessageBox.Show("Please enter your current password in the Current Password box on the left before disabling 2FA.", "Current Password Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    currentpasstxt.Focus();
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to disable Two-Factor Authentication for your account?",
                    "Disable 2FA",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (confirm != DialogResult.Yes)
                    return;

                try
                {
                    string authQuery = "SELECT Password FROM Users WHERE UserID = @UserID";
                    DataTable authDt = DB.GetTable(authQuery, new SqlParameter[]
                    {
                        new SqlParameter("@UserID", GlobalVariables.storeduserid)
                    });

                    if (authDt.Rows.Count == 0 ||
                        !string.Equals(authDt.Rows[0]["Password"].ToString(), ComputeSha256Hash(currentPassword), StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("Current password is incorrect.", "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        currentpasstxt.Focus();
                        return;
                    }

                    string disableQuery = "UPDATE Users SET IsTwoFactorEnabled = 0, TwoFactorSecret = NULL WHERE UserID = @UserID";
                    SqlParameter[] disableParams = new SqlParameter[]
                    {
                        new SqlParameter("@UserID", GlobalVariables.storeduserid)
                    };

                    bool success = DB.ExecuteTransaction(
                        new string[] { disableQuery },
                        new SqlParameter[][] { disableParams }
                    );

                    if (success)
                    {
                        isTwoFactorEnabled = false;
                        enable2fa.Text = "Enable 2FA";
                        currentpasstxt.Text = string.Empty;
                        label2fa.Text = "2FA is disabled";

                        ResetTwoFactorSetupUI();

                        MessageBox.Show("Two-Factor Authentication has been disabled.", "2FA Disabled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        label2fa.Refresh(); 
                        enable2fa.Refresh();
                    }
                    else
                    {
                        MessageBox.Show("Failed to disable 2FA. The transaction was rolled back.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error disabling 2FA: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                label2fa.Refresh();
                enable2fa.Refresh();
            }
        }

        private async void copybtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(manualcopytxt.Text))
                return;

            Clipboard.SetText(manualcopytxt.Text);
            string originalText = copybtn.Text;
            copybtn.Text = "Copied!";
            await Task.Delay(1500);
            if (!this.IsDisposed)
            {
                copybtn.Text = originalText;
            }
        }

        private void verifycancel_Click(object sender, EventArgs e)
        {
            ResetTwoFactorSetupUI();
        }

        private void activatebtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(pendingSecret))
            {
                MessageBox.Show("Click \"Enable 2FA\" first to generate your setup key.", "2FA Setup", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string code = verifycodetxt.Text.Trim();
            if (code.Length != 6)
            {
                MessageBox.Show("Please enter the 6-digit code from Microsoft Authenticator.", "Invalid Code Length", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                verifycodetxt.Focus();
                return;
            }

            try
            {
                byte[] secretBytes = Base32Encoding.ToBytes(pendingSecret);
                Totp totp = new Totp(secretBytes);

                bool isValid = totp.VerifyTotp(code, out long _, new VerificationWindow(previous: 1, future: 1));
                if (!isValid)
                {
                    MessageBox.Show("The 6-digit code is incorrect or expired. Please check your Authenticator app and try again.", "Verification Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    verifycodetxt.Text = string.Empty;
                    verifycodetxt.Focus();
                    return;
                }

                string enableQuery = "UPDATE Users SET TwoFactorSecret = @Secret, IsTwoFactorEnabled = 1 WHERE UserID = @UserID";
                SqlParameter[] enableParams = new SqlParameter[]
                {
                    new SqlParameter("@Secret", pendingSecret),
                    new SqlParameter("@UserID", GlobalVariables.storeduserid)
                };

                bool success = DB.ExecuteTransaction(
                    new string[] { enableQuery },
                    new SqlParameter[][] { enableParams }
                );

                if (success)
                {
                    isTwoFactorEnabled = true;
                    enable2fa.Text = "Disable 2FA";
                    ResetTwoFactorSetupUI();
                    label2fa.Text = "2FA is enabled";

                    MessageBox.Show("Two-Factor Authentication is now active!", "2FA Enabled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    label2fa.Refresh();
                    enable2fa.Refresh();
                }
                else
                {
                    MessageBox.Show("Failed to save 2FA settings. The transaction was rolled back.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error activating 2FA: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            label2fa.Refresh();
            enable2fa.Refresh();
        }
    }
}