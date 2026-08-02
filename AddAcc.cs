using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Capstone_Montalan
{
    public partial class AddAcc : Form
    {
        public AddAcc()
        {
            InitializeComponent();
            addrole_cmbox.SelectedIndex = 0; // Set default selected index to 0 
        }

        private void AddAcc_Load(object sender, EventArgs e)
        {

        }

        private void createbtn_Click(object sender, EventArgs e)
        {
            string username = adduser_txtbox.Text.Trim();
            string password = addpass_txtbox.Text.Trim();
            string confirmPassword = confirmpass_txtbox.Text.Trim();
            string role = addrole_cmbox.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword) || string.IsNullOrEmpty(role))
            {   
               AddAccEmptyField emptyfield = new AddAccEmptyField();
                emptyfield.ShowDialog();
                return;
            }

            if (password != confirmPassword)
            {
                AddAccPassNoMatch passNoMatch = new AddAccPassNoMatch();
                passNoMatch.ShowDialog();
                return;
            }

            try
            {
                string query = "INSERT INTO Users (Username, Password, Role) VALUES (@Username, @Password, @Role)";

                SqlParameter[] parameters = new SqlParameter[]
                {
                new SqlParameter("@Username", username),
                new SqlParameter("@Password", password),
                new SqlParameter("@Role", role)
                };

                DB.ExecuteNonQuery(query, parameters);

                AddAccSuccess success = new AddAccSuccess();
                success.ShowDialog();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creating account: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cancelbtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
    }

