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
            

        }



        

        //---------- LOCKOUT LOGIC VARIABLES AND METHODS ----------
        int loginAttempts = 0;
        int lockoutSeconds = 30;
        bool isLockedOut = false;
        private void StartLockout()
        {
            isLockedOut = true;
            lockoutSeconds = 30; // Set the countdown
            loginbtn.Enabled = false; // Physically disable the button
            lockout.Start(); // Start the Timer tool you added
            loginbtn.Refresh(); // Update the button text immediately

            MessageBox.Show("Too many failed attempts. Access disabled for 30 seconds.", "Security Alert");
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lockoutSeconds--; // Subtract 1 second every tick

            if (lockoutSeconds <= 0)
            {
                // RESET EVERYTHING
                lockout.Stop();
                isLockedOut = false;
                loginAttempts = 0;
                loginbtn.Enabled = true; // Turn the button back on
                loginbtn.Text = "Login"; // Put the original text back
            }
            else
            {
                //Show the remaining seconds on the button itself
                loginbtn.Text = $"Wait ({lockoutSeconds}s)";
            }
        }




        //---------- LOGIN BUTTON CLICK EVENT ----------
        private void loginbtn_Click(object sender, EventArgs e)
        {
            Login();
        }
        
        

        private void Login()
        {
            // Validation Check 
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

            // Connection String
            string connString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\InventoryDB.mdf;Integrated Security=True";

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();

                    // 4. Select the 'Role' column 
                    string query = "SELECT UserID, Role FROM Users WHERE Username = @user AND Password = @pass";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", username_txtbox.Text);

                        // Scramble what the user typed into the textbox
                        string hashedPassword = HashPassword(password_txtbox.Text);

                        // Send the scrambled version to the database check
                        cmd.Parameters.AddWithValue("@pass", hashedPassword);


                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {

                            if (reader.Read()) // LOGIN SUCCESS
                            {
                                int userID = Convert.ToInt32(reader["UserID"]); //Extract the user ID
                                string userRole = reader["Role"].ToString(); // Extract the Role
                                loginAttempts = 0; // Reset the lockout counter on a successful login

                                GlobalVariables.storeduserid = userID;
                                GlobalVariables.storedusername = username_txtbox.Text;

                                // Pass the role into the Dashboard
                                Dashboard dash = new Dashboard(userRole);
                                dash.Show();
                                this.Hide();
                            }
                            else // LOGIN FAILED
                            {
                                //This is where the lockout logic belongs!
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

        private string HashPassword(string rawPassword)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // Convert the password to a byte array and hash it
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawPassword));

                // Convert the byte array back to a string
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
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
