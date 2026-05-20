using System.Configuration;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace IncomeExpenseTrackingManagementSystem
{
    public partial class expense : Form
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["ProjDB"].ConnectionString;

        public expense()
        {
            InitializeComponent();

            // Manually add event handlers after InitializeComponent
            addbtn.Click += new EventHandler(addbtn_Click);
            updatebtn.Click += new EventHandler(updatebtn_Click);
            deletebtn.Click += new EventHandler(deletebtn_Click);
            clearbtn.Click += new EventHandler(clearbtn_Click);
            labelControl1.Click += new EventHandler(labelControl1_Click);
            backbtn.Click += new EventHandler(backbtn_Click);

            // Load expenses into the DataGridView
            LoadExpenses();
        }

        // Load Expenses from DB
        private void LoadExpenses()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter("GetAllExpenses", connection);
                adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                dataGridView1.DataSource = dataTable;
            }
        }

        // Add Record
        private void addbtn_Click(object sender, EventArgs e)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("AddExpense", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@category", comboBox1.Text);
                cmd.Parameters.AddWithValue("@item", textBox1.Text);
                cmd.Parameters.AddWithValue("@cost", decimal.Parse(textBox2.Text));
                cmd.Parameters.AddWithValue("@description", richTextBox1.Text);
                cmd.Parameters.AddWithValue("@expense_date", dateTimePicker1.Value);

                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show("Record Added Successfully");
                LoadExpenses();
            }
        }

        // Update Record
        private void updatebtn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("UpdateExpense", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@category", comboBox1.Text);
                    cmd.Parameters.AddWithValue("@item", textBox1.Text);
                    cmd.Parameters.AddWithValue("@cost", decimal.Parse(textBox2.Text));
                    cmd.Parameters.AddWithValue("@description", richTextBox1.Text);
                    cmd.Parameters.AddWithValue("@expense_date", dateTimePicker1.Value);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                    connection.Close();

                    MessageBox.Show("Record Updated Successfully");
                    LoadExpenses();
                }
            }
            else
            {
                MessageBox.Show("Please select a record to update.");
            }
        }

        // Delete Record
        private void deletebtn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("DeleteExpense", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", id);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                    connection.Close();

                    MessageBox.Show("Record Deleted Successfully");
                    LoadExpenses();
                }
            }
            else
            {
                MessageBox.Show("Please select a record to delete.");
            }
        }

        // Clear Form
        private void clearbtn_Click(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = -1;
            textBox1.Clear();
            textBox2.Clear();
            richTextBox1.Clear();
            dateTimePicker1.Value = DateTime.Now;
        }

        // Logout Confirmation
        private void labelControl1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // Go Back to Main Form
        private void backbtn_Click(object sender, EventArgs e)
        {
            MainForm mf = new MainForm();
            mf.Show();
            this.Close();
        }
    }
}
