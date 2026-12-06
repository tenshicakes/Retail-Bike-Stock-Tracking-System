using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace Capstone_Montalan
{
    public partial class ProfileDetails : Form
    {
        public ProfileDetails()
        {
            InitializeComponent();

            usernametxt.Text = GlobalVariables.storedusername;

            currentpasstxt.Text = "";
            changepasstxt.Text = "";
            confirmpasstxt.Text = "";

            currentpasstxt.UseSystemPasswordChar = true;
            changepasstxt.UseSystemPasswordChar = true;
            confirmpasstxt.UseSystemPasswordChar = true;
        }

        private void cancelbtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ProfileDetails_Load(object sender, EventArgs e)
        {
            usernametxt.Text = GlobalVariables.storedusername;
        }

        private void savebtn_Click(object sender, EventArgs e)
        {
            string newUsername = usernametxt.Text.Trim();
            string currentPassword = currentpasstxt.Text.Trim();
            string newPassword = changepasstxt.Text.Trim();
            string confirmPassword = confirmpasstxt.Text.Trim();

            string originalUsername = (GlobalVariables.storedusername ?? string.Empty).Trim();

            bool isUsernameChanged = !string.Equals(newUsername, originalUsername, StringComparison.Ordinal);
            bool isPasswordChanged = !string.IsNullOrEmpty(newPassword) || !string.IsNullOrEmpty(confirmPassword);

            
            if (!isUsernameChanged && !isPasswordChanged)
            {
                usernametxt.Text = originalUsername;
                return;
            }

           
            if (string.IsNullOrEmpty(newUsername))
            {
                UsernameEmpty userempty = new UsernameEmpty();
                userempty.ShowDialog();
                usernametxt.Focus();
                return;
            }

            
            if (string.IsNullOrEmpty(currentPassword))
            {
                EnterPass enter = new EnterPass();
                enter.ShowDialog();
                currentpasstxt.Focus();
                return;
            }

            
            if (isPasswordChanged)
            {
                if (newPassword.Length < 8)
                {
                    PassTooShort tooshort = new PassTooShort();
                    tooshort.ShowDialog();
                    changepasstxt.Focus();
                    return;
                }

                if (newPassword != confirmPassword)
                {
                    PasswordNotMatch notmatch = new PasswordNotMatch();
                    notmatch.ShowDialog();
             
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
                    IncorrectPass wrongpass = new IncorrectPass();
                    wrongpass.ShowDialog();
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
                        AddAccSameName samename = new AddAccSameName();
                        samename.ShowDialog();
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

                    EditAccSuccess accsuccess = new EditAccSuccess();
                    accsuccess.ShowDialog();

                    return;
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
    }
}
