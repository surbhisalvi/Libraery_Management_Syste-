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

namespace Inventory_Management_System
{
    public partial class RegistrationForm : Form
    {
        // ✅ SqlConnection moved inside the class
        SqlConnection con = new SqlConnection(
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\nandanisalvi\Desktop\surbhi]\Library\info-com\LIbrary_Management_System\Database1.mdf;Integrated Security=True"
        );

        public RegistrationForm()
        {
            InitializeComponent();
        }

        private void RegistrationForm_Load(object sender, EventArgs e)
        {
        }

        private void registerBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(registerUsername.Text) ||
                string.IsNullOrWhiteSpace(registerPAssword.Text))
            {
                MessageBox.Show("Please fill all blank fields", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                // ✅ Check if username already exists
                string checkUsername = "SELECT COUNT(*) FROM users WHERE Username = @Username";
                using (SqlCommand checkCMD = new SqlCommand(checkUsername, con))
                {
                    checkCMD.Parameters.AddWithValue("@Username", registerUsername.Text.Trim());

                    int count = (int)checkCMD.ExecuteScalar();
                    if (count > 0)
                    {
                        MessageBox.Show(registerUsername.Text.Trim() + " is already taken",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                // ✅ Insert new user
                DateTime today = DateTime.Now;
                string insertData = "INSERT INTO users (Username, Password) " +
                                    "VALUES (@Username, @Password)";

                using (SqlCommand insertCMD = new SqlCommand(insertData, con))
                {
                    // NOTE: Add Email input field in your form if not present
                    
                    insertCMD.Parameters.AddWithValue("@Username", registerUsername.Text.Trim());
                    insertCMD.Parameters.AddWithValue("@Password", registerPAssword.Text.Trim());
                   

                    insertCMD.ExecuteNonQuery();

                    MessageBox.Show("Registered successfully!", "Information",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    Form1 form1 = new Form1();
                    form1.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error connecting Database: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        private void registerShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            registerPAssword.PasswordChar = registerShowPassword.Checked ? '\0' : '*';
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
