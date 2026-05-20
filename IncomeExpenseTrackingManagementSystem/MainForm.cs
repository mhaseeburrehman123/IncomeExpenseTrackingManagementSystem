using System.Configuration;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IncomeExpenseTrackingManagementSystem
{
    public partial class MainForm : Form
    {
        private DataGridView dataGridView1; // Declare dataGridView1 as a class-level variable

        public MainForm()
        {
            InitializeComponent();

            // Create and add the DataGridView to the form (if not done in the designer)
            dataGridView1 = new DataGridView();
            dataGridView1.Dock = DockStyle.Fill;
            this.Controls.Add(dataGridView1);

        }

        private void labelControl1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void logout_btn_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                LOGIN loginForm = new LOGIN();
                loginForm.Show();
                this.Hide();
            }
        }

        private void Add_category_btn_Click_1(object sender, EventArgs e)
        {

                CategoryForm categoryForm = new CategoryForm();

                categoryForm.Show();
                this.Hide();
        }


        private void Income_btn_Click(object sender, EventArgs e)
        {
            Income inForm = new Income();  
            inForm.Show();                
            this.Hide();                

        }

        private void expense_btn_Click(object sender, EventArgs e)
        {
            expense exForm = new expense();
            exForm.Show();
            this.Hide();
        }

        private void dashboard_btn_Click(object sender, EventArgs e)
        {
            Dashboard db = new Dashboard();
            db.Show();
            this.Hide();
        }
    }
}