using System.Configuration;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace IncomeExpenseTrackingManagementSystem
{
    public partial class SIGNUP : Form
    {
        SqlConnection connection = new SqlConnection(@"Data Source=HASEEB\SQLEXPRESS;Initial Catalog=ProjDB;Integrated Security=True");

        public SIGNUP()
        {
            InitializeComponent();

            textBox2.UseSystemPasswordChar = true;
            textBox3.UseSystemPasswordChar = true;
        }

        private bool checkConnection()
        {
            return connection.State == ConnectionState.Closed;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = !checkBox1.Checked;
            textBox3.UseSystemPasswordChar = !checkBox1.Checked;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();
            string confirmPassword = textBox3.Text.Trim();

            // Regex patterns
            Regex usernameRegex = new Regex(@"^(?!\d)[a-zA-Z0-9_]{3,15}$");
            Regex passwordRegex = new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$");

            // Input validations
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!usernameRegex.IsMatch(username))
            {
                MessageBox.Show("Username must be 3-15 characters long, contain only letters, numbers, or underscores, and must not start with a number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!passwordRegex.IsMatch(password))
            {
                MessageBox.Show("Password must be at least 8 characters long, include one uppercase letter, one lowercase letter, one number, and one special character.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Save to the database
            try
            {
                if (checkConnection())
                {
                    connection.Open();
                }

                // Check if username already exists
                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(1) FROM Users WHERE Username = @username", connection);
                checkCmd.Parameters.AddWithValue("@username", username);
                int userExists = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (userExists > 0)
                {
                    MessageBox.Show("Username already exists. Please choose a different one.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Insert new user into the database
                SqlCommand cmd = new SqlCommand("INSERT INTO Users (Username, Password) VALUES (@username, @password)", connection);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Registration successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Redirect to login form
                LOGIN loginform = new LOGIN();
                loginform.Show();
                this.Hide();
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

        private void label5_Click(object sender, EventArgs e)
        {
            LOGIN loginform = new LOGIN();
            loginform.Show();
            this.Hide();
        }

        private void signup_btn_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();
            string confirmPassword = textBox3.Text.Trim();

            // Regex patterns
            Regex usernameRegex = new Regex(@"^(?!\d)[a-zA-Z0-9_]{3,15}$");
            Regex passwordRegex = new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$");

            // Input validations
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!usernameRegex.IsMatch(username))
            {
                MessageBox.Show("Username must be 3-15 characters long, contain only letters, numbers, or underscores, and must not start with a number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!passwordRegex.IsMatch(password))
            {
                MessageBox.Show("Password must be at least 8 characters long, include one uppercase letter, one lowercase letter, one number, and one special character.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Save to the database
            try
            {
                if (connection.State == ConnectionState.Closed)
                {
                    connection.Open();
                }

                // Check if username already exists
                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(1) FROM Users WHERE Username = @username", connection);
                checkCmd.Parameters.AddWithValue("@username", username);
                int userExists = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (userExists > 0)
                {
                    MessageBox.Show("Username already exists. Please choose a different one.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Insert new user into the database
                SqlCommand cmd = new SqlCommand("INSERT INTO Users (Username, Password) VALUES (@username, @password)", connection);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Registration successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Redirect to login form
                LOGIN loginform = new LOGIN();
                loginform.Show();
                this.Hide();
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
    }
}