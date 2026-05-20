using System.Configuration;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace IncomeExpenseTrackingManagementSystem
{
    public partial class CategoryForm : Form
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["ProjDB"].ConnectionString;

        public CategoryForm()
        {
            InitializeComponent();
            LoadCategories();
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);

        }

        private void LoadCategories()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter("GetAllCategories", connection);
                    adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridView1.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }


        private void addbtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || comboBox1.SelectedIndex == -1 || comboBox2.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill in all fields.",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("InsertCategory", connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    cmd.Parameters.AddWithValue("@CategoryName", textBox1.Text.Trim());
                    cmd.Parameters.AddWithValue("@CategoryType", comboBox2.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@CategoryStatus", comboBox1.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@InsertDate", DateTime.Now);

                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Category added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCategories();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding category: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void updatebtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || comboBox1.SelectedIndex == -1 || comboBox2.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill in all fields.",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return;
            }

            try
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    int categoryId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["CategoryID"].Value);

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        SqlCommand cmd = new SqlCommand("UpdateCategory", connection)
                        {
                            CommandType = CommandType.StoredProcedure
                        };

                        cmd.Parameters.AddWithValue("@CategoryName", textBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@CategoryType", comboBox2.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@CategoryStatus", comboBox1.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@CategoryID", categoryId);

                        // Add the InsertDate parameter (you can use DateTime.Now or a specific date)
                        cmd.Parameters.AddWithValue("@InsertDate", DateTime.Now);

                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Category updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCategories();
                }
                else
                {
                    MessageBox.Show("Please select a category to update.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating category: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void clearbtn_Click_1(object sender, EventArgs e)
        {
            // Check if fields are already empty before showing the message
            if (string.IsNullOrWhiteSpace(textBox1.Text) && comboBox1.SelectedIndex == -1 && comboBox2.SelectedIndex == -1 && string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Nothing to clear. All fields are already empty.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Clear the fields
            textBox1.Clear();   // Clears CategoryName
            textBox2.Clear();   // Clears CategoryID
            comboBox1.SelectedIndex = -1; // Clears CategoryStatus
            comboBox2.SelectedIndex = -1; // Clears CategoryType
            dateTimePicker1.Value = DateTime.Now; // Resets DateTimePicker to current date
        }


        private void deletebtn_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    int categoryId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["CategoryID"].Value);

                    DialogResult dialogResult = MessageBox.Show("Are you sure you want to delete this category?",
                                                                "Confirm Deletion",
                                                                MessageBoxButtons.YesNo,
                                                                MessageBoxIcon.Question);

                    if (dialogResult == DialogResult.Yes)
                    {
                        using (SqlConnection connection = new SqlConnection(connectionString))
                        {
                            connection.Open();
                            SqlCommand cmd = new SqlCommand("DeleteCategory", connection)
                            {
                                CommandType = CommandType.StoredProcedure
                            };

                            cmd.Parameters.AddWithValue("@CategoryID", categoryId);
                            cmd.ExecuteNonQuery();
                        }
                        MessageBox.Show("Category deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadCategories();
                    }
                }
                else
                {
                    MessageBox.Show("Please select a category to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting category: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                // Ensure a valid row index is clicked
                if (e.RowIndex >= 0 && dataGridView1.Rows[e.RowIndex].Cells["CategoryName"].Value != null)
                {
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                    // Set CategoryID in the CategoryID text box (Assuming you have a CategoryID TextBox named categoryIdTextBox)
                    textBox2.Text = row.Cells["CategoryID"].Value?.ToString() ?? string.Empty;

                    // Fill textBox1 with CategoryName
                    textBox1.Text = row.Cells["CategoryName"].Value?.ToString() ?? string.Empty;

                    // Set comboBox1 with CategoryStatus if the value exists
                    string statusValue = row.Cells["CategoryStatus"].Value?.ToString();
                    if (comboBox1.Items.Contains(statusValue))
                    {
                        comboBox1.SelectedItem = statusValue;
                    }
                    else
                    {
                        comboBox1.SelectedIndex = -1; // Clear selection if the value doesn't match
                    }

                    // Set comboBox2 with CategoryType if the value exists
                    string typeValue = row.Cells["CategoryType"].Value?.ToString();
                    if (comboBox2.Items.Contains(typeValue))
                    {
                        comboBox2.SelectedItem = typeValue;
                    }
                    else
                    {
                        comboBox2.SelectedIndex = -1; // Clear selection if the value doesn't match
                    }

                    // If you have a date field, you can set it here
                    // Assuming you have a DateTimePicker control named dateTimePicker1
                    if (row.Cells["InsertDate"].Value != null && DateTime.TryParse(row.Cells["InsertDate"].Value.ToString(), out DateTime insertDate))
                    {
                        dateTimePicker1.Value = insertDate;
                    }
                    else
                    {
                        dateTimePicker1.Value = DateTime.Now; // Set to current date or any default value
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error selecting row data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void backbtn_Click(object sender, EventArgs e)
        {
            MainForm mf = new MainForm();
            mf.Show();
            this.Close();
        }

        private void labelControl2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}