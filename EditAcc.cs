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

        private int targetUserId;
        public EditAcc(int userId, string username, string role)
        {
            InitializeComponent();
            targetUserId = userId;

            editusername_txtbox.Text = username;
            editrole_cmbox.SelectedItem = role; 
            editpass_txtbox.Text = ""; 
            editpass_txtbox.UseSystemPasswordChar = true; 
        }


        private void savechangesbtn_Click(object sender, EventArgs e)
        {
            string newUsername = editusername_txtbox.Text.Trim();
            string newRole = editrole_cmbox.SelectedItem?.ToString();
            string newPassword = editpass_txtbox.Text.Trim();

            if (string.IsNullOrEmpty(newUsername) || string.IsNullOrEmpty(newRole))
            {
                MessageBox.Show("Username and Role cannot be empty.", "Missing Fields", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                DB.ExecuteNonQuery(query, parameters.ToArray());

                EditAccSuccess sucess = new EditAccSuccess();
                sucess.ShowDialog();

                this.Close();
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
