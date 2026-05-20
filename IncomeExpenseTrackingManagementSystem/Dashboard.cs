using System.Configuration;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace IncomeExpenseTrackingManagementSystem
{
    public partial class Dashboard : Form
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["ProjDB"].ConnectionString;

        public Dashboard()
        {
            InitializeComponent();
            LoadTodayIncome();       // Automatically fetch today's income on form load
            LoadYesterdayIncome();   // Fetch yesterday's income
            LoadMonthlyIncome();     // Fetch current month's income
            LoadYearlyIncome();      // Fetch current year's income
            LoadTodayExpense();      // Fetch today's expense
            LoadYesterdayExpense();  // Fetch yesterday's expense
            LoadMonthlyExpense();    // Fetch current month's expense
            LoadYearlyExpense();     // Fetch current year's expense

            totalIncome_Click(null, null);
            totalexpense_Click(null, null);
        }

        private void labelControl1_Click(object sender, EventArgs e)
        {
            // Exit the application
            Application.Exit();
        }

        private void backbtn_Click(object sender, EventArgs e)
        {
            MainForm mf = new MainForm();
            mf.Show();
            this.Close();
        }

        // Income methods
        private void LoadTodayIncome()
        {
            LoadIncomeForDate(DateTime.Today, income_totalincome);
        }

        private void LoadYesterdayIncome()
        {
            LoadIncomeForDate(DateTime.Today.AddDays(-1), income_yesterdayincome);
        }

        private void LoadMonthlyIncome()
        {
            int currentMonth = DateTime.Today.Month;
            int currentYear = DateTime.Today.Year;
            LoadIncomeForMonth(currentMonth, currentYear, income_thismonthincome);
        }

        private void LoadYearlyIncome()
        {
            int currentYear = DateTime.Today.Year;
            LoadIncomeForYear(currentYear, income_thisyearincome);
        }

        private void LoadIncomeForDate(DateTime date, Label incomeLabel)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT SUM(Cost) FROM Income WHERE CONVERT(date,IncomeDate) = @date_in";
                SqlCommand cmd = new SqlCommand(query, connection);

                cmd.Parameters.AddWithValue("@date_in", date);

                try
                {
                    connection.Open();
                    object result = cmd.ExecuteScalar();

                    if (result == DBNull.Value || result == null)
                    {
                        incomeLabel.Text = "$0.00";
                    }
                    else
                    {
                        decimal income = Convert.ToDecimal(result);
                        incomeLabel.Text = income.ToString("C");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error fetching income for the selected date: " + ex.Message);
                }
                finally
                {
                    connection.Close();
                }
            }
        }

        private void LoadIncomeForMonth(int month, int year, Label incomeLabel)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT SUM(Cost) FROM Income WHERE MONTH(IncomeDate) = @month_in AND YEAR(IncomeDate) = @year_in";
                SqlCommand cmd = new SqlCommand(query, connection);

                cmd.Parameters.AddWithValue("@month_in", month);
                cmd.Parameters.AddWithValue("@year_in", year);

                try
                {
                    connection.Open();
                    object result = cmd.ExecuteScalar();

                    if (result == DBNull.Value || result == null)
                    {
                        incomeLabel.Text = "$0.00";
                    }
                    else
                    {
                        decimal income = Convert.ToDecimal(result);
                        incomeLabel.Text = income.ToString("C");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error fetching monthly income: " + ex.Message);
                }
                finally
                {
                    connection.Close();
                }
            }
        }

        private void LoadIncomeForYear(int year, Label incomeLabel)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT SUM(Cost) FROM Income WHERE YEAR(IncomeDate) = @year_in";
                SqlCommand cmd = new SqlCommand(query, connection);

                cmd.Parameters.AddWithValue("@year_in", year);

                try
                {
                    connection.Open();
                    object result = cmd.ExecuteScalar();

                    if (result == DBNull.Value || result == null)
                    {
                        incomeLabel.Text = "$0.00";
                    }
                    else
                    {
                        decimal income = Convert.ToDecimal(result);
                        incomeLabel.Text = income.ToString("C");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error fetching yearly income: " + ex.Message);
                }
                finally
                {
                    connection.Close();
                }
            }
        }

        // Expense methods
        private void LoadTodayExpense()
        {
            LoadExpenseForDate(DateTime.Today, expense_totalexpense);
        }

        private void LoadYesterdayExpense()
        {
            LoadExpenseForDate(DateTime.Today.AddDays(-1), expense_yesterdayexpense);
        }

        private void LoadMonthlyExpense()
        {
            int currentMonth = DateTime.Today.Month;
            int currentYear = DateTime.Today.Year;
            LoadExpenseForMonth(currentMonth, currentYear, expense_thismonthincome);
        }

        private void LoadYearlyExpense()
        {
            int currentYear = DateTime.Today.Year;
            LoadExpenseForYear(currentYear, expense_thisyearincome);
        }

        private void LoadExpenseForDate(DateTime date, Label expenseLabel)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT SUM(Cost) FROM Expense WHERE CONVERT(date,expense_date) = @date_in";
                SqlCommand cmd = new SqlCommand(query, connection);

                cmd.Parameters.AddWithValue("@date_in", date);

                try
                {
                    connection.Open();
                    object result = cmd.ExecuteScalar();

                    if (result == DBNull.Value || result == null)
                    {
                        expenseLabel.Text = "$0.00";
                    }
                    else
                    {
                        decimal expense = Convert.ToDecimal(result);
                        expenseLabel.Text = expense.ToString("C");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error fetching expense for the selected date: " + ex.Message);
                }
                finally
                {
                    connection.Close();
                }
            }
        }

        private void LoadExpenseForMonth(int month, int year, Label expenseLabel)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT SUM(Cost) FROM Expense WHERE MONTH(expense_date) = @month_in AND YEAR(expense_date) = @year_in";
                SqlCommand cmd = new SqlCommand(query, connection);

                cmd.Parameters.AddWithValue("@month_in", month);
                cmd.Parameters.AddWithValue("@year_in", year);

                try
                {
                    connection.Open();
                    object result = cmd.ExecuteScalar();

                    if (result == DBNull.Value || result == null)
                    {
                        expenseLabel.Text = "$0.00";
                    }
                    else
                    {
                        decimal expense = Convert.ToDecimal(result);
                        expenseLabel.Text = expense.ToString("C");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error fetching monthly expense: " + ex.Message);
                }
                finally
                {
                    connection.Close();
                }
            }
        }

        private void LoadExpenseForYear(int year, Label expenseLabel)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT SUM(Cost) FROM Expense WHERE YEAR(expense_date) = @year_in";
                SqlCommand cmd = new SqlCommand(query, connection);

                cmd.Parameters.AddWithValue("@year_in", year);

                try
                {
                    connection.Open();
                    object result = cmd.ExecuteScalar();

                    if (result == DBNull.Value || result == null)
                    {
                        expenseLabel.Text = "$0.00";
                    }
                    else
                    {
                        decimal expense = Convert.ToDecimal(result);
                        expenseLabel.Text = expense.ToString("C");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error fetching yearly expense: " + ex.Message);
                }
                finally
                {
                    connection.Close();
                }
            }
        }

        // Event handlers for expense clicks (you can attach these to your UI controls)
        private void expense_totalexpense_Click(object sender, EventArgs e)
        {
            LoadTodayExpense();  // Trigger today’s expense calculation when clicked
        }

        private void expense_thismonthincome_Click(object sender, EventArgs e)
        {
            LoadMonthlyExpense();  // Trigger this month's expense calculation when clicked
        }

        private void expense_thisyearincome_Click(object sender, EventArgs e)
        {
            LoadYearlyExpense();  // Trigger this year's expense calculation when clicked
        }

        private void expense_yesterdayexpense_Click(object sender, EventArgs e)
        {
            LoadYesterdayExpense();  // Trigger yesterday’s expense calculation when clicked
        }


        private void totalIncome_Click(object sender, EventArgs e)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Query to get the total income (sum of 'Cost' column)
                string query = "SELECT SUM(Cost) FROM Income";
                SqlCommand cmd = new SqlCommand(query, connection);

                try
                {
                    connection.Open();
                    object result = cmd.ExecuteScalar();

                    // Assuming totalIncomeLabel is the label where you want to show the total income
                    if (result == DBNull.Value || result == null)
                    {
                        totalIncome.Text = "$0.00"; // Set label text to $0.00 if no data found
                    }
                    else
                    {
                        decimal income = Convert.ToDecimal(result);
                        totalIncome.Text = income.ToString("C");
                    }
                    
                    
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error fetching total income: " + ex.Message);
                }
                finally
                {
                    connection.Close();
                }
            }
        }

        private void totalexpense_Click(object sender, EventArgs e)
        {
           
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    // Query to get the total expenses (sum of 'Cost' column)
                    string query = "SELECT SUM(Cost) FROM Expense"; // Assuming 'Cost' is the column for expenses
                    SqlCommand cmd = new SqlCommand(query, connection);

                    try
                    {
                        connection.Open();
                        object result = cmd.ExecuteScalar();

                        // Assuming totalExpenseLabel is the label where you want to show the total expense
                        if (result == DBNull.Value || result == null)
                        {
                          totalexpense.Text = "$0.00"; // Set label text to $0.00 if no data found
                        }
                        else
                        {
                            // Convert the result to a decimal and display it in the label
                            decimal totalExpenseAmount = Convert.ToDecimal(result); // Renamed variable to avoid conflict
                        totalexpense.Text = totalExpenseAmount.ToString("C"); // "C" formats the number as currency
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error fetching total expense: " + ex.Message);
                    }
                    finally
                    {
                        connection.Close();
                    }
                }
        }
        private void Dashboard_Load(object sender, EventArgs e)
        {
            // Call the total income and total expense methods on load
            totalIncome_Click(null, null);
            totalexpense_Click(null, null);
        }
    }
}
