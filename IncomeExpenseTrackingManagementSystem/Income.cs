using System.Configuration;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace IncomeExpenseTrackingManagementSystem
{
    public partial class Income : Form
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["ProjDB"].ConnectionString;

        public Income()
        {
            InitializeComponent();
            LoadData();
            // Adding CellClick event after InitializeComponent
            dataGridView1.CellClick += new DataGridViewCellEventHandler(this.dataGridView1_CellClick);
        }

        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter("GetAllIncome", conn);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void addbtn_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("InsertIncome", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Category", comboBox1.Text);
                cmd.Parameters.AddWithValue("@Item", textBox1.Text);
                cmd.Parameters.AddWithValue("@Cost", decimal.Parse(textBox2.Text));
                cmd.Parameters.AddWithValue("@Description", richTextBox1.Text);
                cmd.Parameters.AddWithValue("@IncomeDate", dateTimePicker1.Value);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Income record added successfully!");
                ClearFields();
                LoadData();
            }
        }

        private void updatebtn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("UpdateIncome", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.Parameters.AddWithValue("@Category", comboBox1.Text);
                    cmd.Parameters.AddWithValue("@Item", textBox1.Text);
                    cmd.Parameters.AddWithValue("@Cost", decimal.Parse(textBox2.Text));
                    cmd.Parameters.AddWithValue("@Description", richTextBox1.Text);
                    cmd.Parameters.AddWithValue("@IncomeDate", dateTimePicker1.Value);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Income record updated successfully!");
                    ClearFields();
                    LoadData();
                }
            }
            else
            {
                MessageBox.Show("Please select a record to update.");
            }
        }

        private void deletebtn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("DeleteIncome", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", id);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Income record deleted successfully!");
                    ClearFields();
                    LoadData();
                }
            }
            else
            {
                MessageBox.Show("Please select a record to delete.");
            }
        }

        private void clearbtn_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            comboBox1.SelectedIndex = -1;
            textBox1.Clear();
            textBox2.Clear();
            richTextBox1.Clear();
            dateTimePicker1.Value = DateTime.Now;
        }

        // This is the event handler for the dataGridView1 cell click
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ensure a valid row index is clicked and that data is available
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Auto-fill the fields with data from the clicked row
                comboBox1.SelectedItem = row.Cells["Category"].Value.ToString();
                textBox1.Text = row.Cells["Item"].Value.ToString();
                textBox2.Text = row.Cells["Cost"].Value.ToString();
                richTextBox1.Text = row.Cells["Description"].Value.ToString();
                dateTimePicker1.Value = Convert.ToDateTime(row.Cells["IncomeDate"].Value);
            }
        }

        private void labelControl1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void backbtn_Click(object sender, EventArgs e)
        {
            MainForm mf = new MainForm();
            mf.Show();
            this.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
