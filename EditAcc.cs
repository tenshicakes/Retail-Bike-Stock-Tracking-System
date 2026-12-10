using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Capstone_Montalan
{
    public partial class EditAcc : Form
    {
        private readonly int targetUserId;
        private readonly string originalUsername;
        private readonly string originalRole;
        private readonly bool isTargetBackupAdmin;
        private readonly bool isCurrentBackupAdmin;
        private readonly bool isTargetAdmin;

        public EditAcc(int userId, string username, string role)
        {
            InitializeComponent();
            targetUserId = userId;
            originalUsername = username ?? string.Empty;
            originalRole = role ?? string.Empty;

            isTargetBackupAdmin = string.Equals(originalUsername, "admin-backup", StringComparison.OrdinalIgnoreCase);
            isCurrentBackupAdmin = string.Equals(GlobalVariables.storedusername, "admin-backup", StringComparison.OrdinalIgnoreCase);
            isTargetAdmin = string.Equals(originalRole, "Admin", StringComparison.OrdinalIgnoreCase);

 
            if (!string.IsNullOrEmpty(originalRole) && !editrole_cmbox.Items.Contains(originalRole))
            {
                editrole_cmbox.Items.Add(originalRole);
            }

            editusername_txtbox.Text = originalUsername;
            editrole_cmbox.SelectedItem = originalRole;
            editpass_txtbox.Text = "";
            editpass_txtbox.UseSystemPasswordChar = true;

            ApplyAccessRestrictions();
        }

        private void ApplyAccessRestrictions()
        {
            if (isTargetBackupAdmin)
            {
 
                editusername_txtbox.Enabled = false;
                editrole_cmbox.Enabled = false;
                editpass_txtbox.Focus();
            }
            else if (isCurrentBackupAdmin && isTargetAdmin)
            {
        
                editrole_cmbox.Enabled = false;
            }
        }

        private void savechangesbtn_Click(object sender, EventArgs e)
        {
            string newUsername = isTargetBackupAdmin ? originalUsername : editusername_txtbox.Text.Trim();
            string newRole = (isTargetBackupAdmin || (isCurrentBackupAdmin && isTargetAdmin))
                ? originalRole
                : editrole_cmbox.SelectedItem?.ToString();
            string newPassword = editpass_txtbox.Text.Trim();

            if (string.IsNullOrEmpty(newUsername) || string.IsNullOrEmpty(newRole))
            {
                UsernameEmpty empty = new UsernameEmpty();
                empty.ShowDialog();
                return;
            }

            
            if (isTargetBackupAdmin && string.IsNullOrEmpty(newPassword))
            {
                AdminBackupPassEmpty backupempty = new AdminBackupPassEmpty();
                backupempty.ShowDialog();
                editpass_txtbox.Focus();
                return;
            }

            if (!string.IsNullOrEmpty(newPassword) && newPassword.Length < 8)
            {
                PassTooShort passshort = new PassTooShort();
                passshort.ShowDialog();
                return;
            }

            try
            {
                if (!isTargetBackupAdmin)
                {
                    string checkQuery = "SELECT COUNT(*) FROM Users WHERE LOWER(Username) = LOWER(@Username) AND UserID != @UserID";
                    SqlParameter[] checkParams = new SqlParameter[]
                    {
                        new SqlParameter("@Username", newUsername),
                        new SqlParameter("@UserID", targetUserId)
                    };

                    DataTable checkDt = DB.GetTable(checkQuery, checkParams);
                    if (checkDt.Rows.Count > 0 && Convert.ToInt32(checkDt.Rows[0][0]) > 0)
                    {
                        AddAccSameName samename = new AddAccSameName();
                        samename.ShowDialog();
                        return;
                    }
                }

                string query;
                List<SqlParameter> parameters = new List<SqlParameter>();

                if (!string.IsNullOrEmpty(newPassword))
                {
                    string hashedPassword = ComputeSha256Hash(newPassword);
                    query = "UPDATE Users SET Username = @Username, Role = @Role, Password = @Password WHERE UserID = @UserID";
                    parameters.Add(new SqlParameter("@Password", hashedPassword));
                }
                else
                {
                    query = "UPDATE Users SET Username = @Username, Role = @Role WHERE UserID = @UserID";
                }

                parameters.Add(new SqlParameter("@Username", newUsername));
                parameters.Add(new SqlParameter("@Role", newRole));
                parameters.Add(new SqlParameter("@UserID", targetUserId));

                bool success = DB.ExecuteTransaction(
                    new string[] { query },
                    new SqlParameter[][] { parameters.ToArray() }
                );

                if (success)
                {
                    EditAccSuccess sucess = new EditAccSuccess();
                    sucess.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to update account. The transaction was rolled back.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating account: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
 

        private void cancelbtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void foxBigLabel3_Click(object sender, EventArgs e)
        {

        }

        private void foxBigLabel2_Click(object sender, EventArgs e)
        {

        }

        private void EditAcc_Load(object sender, EventArgs e)
        {

        }

        
    }
}
