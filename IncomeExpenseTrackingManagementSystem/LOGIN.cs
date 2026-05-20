using System.Configuration;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace IncomeExpenseTrackingManagementSystem
{
    public partial class LOGIN : Form
    {
        SqlConnection connection = new SqlConnection(@"Data Source=HASEEB\SQLEXPRESS;Initial Catalog=ProjDB;Integrated Security=True");

        public LOGIN()
        {
            InitializeComponent();

            // Ensure password is masked by default
            textBox2.UseSystemPasswordChar = true;
        }

        private bool checkConnection()
        {
            return connection.State == ConnectionState.Closed;
        }

        private void labelControl1_Click(object sender, EventArgs e)
        {
            // Exit the application
            Application.Exit();
        }


        private void label5_Click(object sender, EventArgs e)
        {
            // Navigate to the registration form
            SIGNUP regform = new SIGNUP();
            regform.Show();
            this.Hide();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text; // Username field
            string password = textBox2.Text; // Password field

            // Validate input fields
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both username and password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                if (checkConnection())
                {
                    connection.Open();
                }

                // Query to check if the user exists in the database based on username and password
                string query = "SELECT COUNT(1) FROM Users WHERE username = @username AND password = @password";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                int count = Convert.ToInt32(cmd.ExecuteScalar());

                if (count == 1)
                {
                    MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Uncomment the following lines to redirect to the dashboard
                    // DashboardForm dashboard = new DashboardForm();
                    // dashboard.Show();
                    // this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid username or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            // Toggle password visibility
            if (checkBox1.Checked)
            {
                textBox2.UseSystemPasswordChar = false; // Show password
            }
            else
            {
                textBox2.UseSystemPasswordChar = true; // Hide password
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text; // Username field
            string password = textBox2.Text; // Password field

            // Validate input fields
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both username and password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Check and open the connection
                if (connection.State == ConnectionState.Closed)
                {
                    connection.Open();
                }

                // Query to verify user credentials with the updated columns (username, password)
                string query = "SELECT COUNT(1) FROM Users WHERE username = @username AND password = @password";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                // Execute the query and get the result
                int count = Convert.ToInt32(cmd.ExecuteScalar());

                if (count == 1)
                {
                    MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                   
                   MainForm mf =new MainForm();
                    mf.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid username or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Close the connection if open
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
