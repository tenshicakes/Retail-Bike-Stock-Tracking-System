using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Capstone_Montalan
{

    public partial class login : Form
    {

        public login()
        {
            InitializeComponent();
            this.FormClosing += loginform_FormClosing;

        }

        private void loginform_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                Application.Exit();
            }
        }



        //======================= LOCKOUT LOGIC VARIABLES AND METHODS =========================

        int loginAttempts = 0;
        int lockoutSeconds = 30;
        bool isLockedOut = false;
        private void StartLockout()
        {
            isLockedOut = true;
            lockoutSeconds = 30; 
            loginbtn.Enabled = false; 
            lockout.Start(); 
            loginbtn.Refresh(); 

            MessageBox.Show("Too many failed attempts. Access disabled for 30 seconds.", "Security Alert");
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lockoutSeconds--; 

            if (lockoutSeconds <= 0)
            {
                
                lockout.Stop();
                isLockedOut = false;
                loginAttempts = 0;
                loginbtn.Enabled = true; 
                loginbtn.Text = "Login"; 
            }
            else
            {
               
                loginbtn.Text = $"Wait ({lockoutSeconds}s)";
            }
        }




        //======================= LOGIN BUTTON CLICK EVENT =========================
        
        private void loginbtn_Click(object sender, EventArgs e) => Login();
        
        private void Login()
        {
            
            if (string.IsNullOrWhiteSpace(username_txtbox.Text) || string.IsNullOrWhiteSpace(password_txtbox.Text))
            {
                MessageBox.Show("Please fill out all fields.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if currently locked out
            if (isLockedOut)
            {
                MessageBox.Show($"Security Lock: Please wait {lockoutSeconds} seconds.", "Locked", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            
            string connString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\InventoryDB.mdf;Integrated Security=True";

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();

                   
                    string query = "SELECT UserID, Role FROM Users WHERE Username = @user AND Password = @pass";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", username_txtbox.Text);

                        

                        // Send the scrambled version to the database check
                        cmd.Parameters.AddWithValue("@pass", password_txtbox.Text);


                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {

                            if (reader.Read()) // LOGIN SUCCESS
                            {
                                int userID = Convert.ToInt32(reader["UserID"]); 
                                string userRole = reader["Role"].ToString(); 
                                loginAttempts = 0; 

                                GlobalVariables.storeduserid = userID;
                                GlobalVariables.storedusername = username_txtbox.Text;

                                // Pass the role into the Dashboard
                                Dashboard dash = new Dashboard(userRole);
                                dash.Show();
                                this.Hide();
                            }
                            else 
                            {
                               
                                loginAttempts++;

                                if (loginAttempts >= 3)
                                {
                                    StartLockout();
                                }
                                else
                                {
                                    MessageBox.Show($"Invalid Username or Password. Attempts remaining: {3 - loginAttempts}", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

       





        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void airForm1_Click(object sender, EventArgs e)
        {
           
        }

       

        private void rightpanel_Click(object sender, EventArgs e)
        {

        }

        private void usernamelbl_Click(object sender, EventArgs e)
        {

        }

        private void dungeonTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void foxLabel1_Click(object sender, EventArgs e)
        {

        }

        private void password_txtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void foxBigLabel1_Click(object sender, EventArgs e)
        {

        }

        

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void password_txtbox_KeyDown(object sender, KeyEventArgs e)
        {
            
               
            
        }
    } 


}
