using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FontAwesome.Sharp;

namespace Payroll_System_Edgar_Miranda
{
    public partial class EntryEmp : Form
    {
        private int selectedEmpId = -1; // store the selected employee ID
        private string connectionString = "Data Source=payroll.db;Version=3;";
        public EntryEmp()
        {
            InitializeComponent();
            LoadEntryData();
        }

        private void LoadEntryData()
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (var adapter = new SQLiteDataAdapter("SELECT eelog.entry_id, eelog.emp_id, emp.first_name || ' ' || emp.last_name AS FullName, eelog.log_date, eelog.am_time_in,eelog.am_time_out, eelog.pm_time_in, eelog.pm_time_out, eelog.total_hours FROM employee_entry_logs eelog INNER JOIN employees_demo emp ON emp.emp_id = eelog.emp_id;", connection))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    entrydataGrid.DataSource = dt;
                }
            }
        }

        private void LoadComboBoxOptions(ComboBox comboBox, string query, string displayMember, string valueMember)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                using (var command = new SQLiteCommand(query, connection))
                using (var adapter = new SQLiteDataAdapter(command))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    comboBox.DataSource = dt;
                    comboBox.DisplayMember = displayMember; // what user sees
                    comboBox.ValueMember = valueMember;     // the hidden key
                }
            }
        }

        private void RegisterTime(int empId, string columnName)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                string today = DateTime.Now.ToString("yyyy-MM-dd");
                string currentTime = DateTime.Now.ToString("hh:mm:ss tt");

                // Check if log already exists for today
                string checkQuery = "SELECT entry_id FROM employee_entry_logs WHERE emp_id = @empId AND log_date = @today";
                int entryId = -1;

                using (var checkCmd = new SQLiteCommand(checkQuery, connection))
                {
                    checkCmd.Parameters.AddWithValue("@empId", empId);
                    checkCmd.Parameters.AddWithValue("@today", today);

                    var result = checkCmd.ExecuteScalar();
                    if (result != null)
                        entryId = Convert.ToInt32(result);
                }

                if (entryId == -1)
                {
                    // Insert new row if not exists
                    string insertQuery = "INSERT INTO employee_entry_logs (emp_id, log_date) VALUES (@empId, @today)";
                    using (var insertCmd = new SQLiteCommand(insertQuery, connection))
                    {
                        insertCmd.Parameters.AddWithValue("@empId", empId);
                        insertCmd.Parameters.AddWithValue("@today", today);
                        insertCmd.ExecuteNonQuery();
                    }

                    entryId = (int)connection.LastInsertRowId;
                }

                // Update the specific column
                string updateQuery = $"UPDATE employee_entry_logs SET {columnName} = @time WHERE entry_id = @entryId";
                using (var updateCmd = new SQLiteCommand(updateQuery, connection))
                {
                    updateCmd.Parameters.AddWithValue("@time", currentTime);
                    updateCmd.Parameters.AddWithValue("@entryId", entryId);
                    updateCmd.ExecuteNonQuery();
                }

                //  Recalculate total hours
                CalculateTotalHours(connection, entryId);

                MessageBox.Show($"{columnName.Replace("_", " ")} recorded at {currentTime}", "Time Log");
            }
        }

        private void CalculateTotalHours(SQLiteConnection connection, int entryId)
        {
            string query = "SELECT am_time_in, am_time_out, pm_time_in, pm_time_out FROM employee_entry_logs WHERE entry_id = @entryId";
            using (var cmd = new SQLiteCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@entryId", entryId);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        TimeSpan total = TimeSpan.Zero;

                        string amIn = reader["am_time_in"]?.ToString();
                        string amOut = reader["am_time_out"]?.ToString();
                        string pmIn = reader["pm_time_in"]?.ToString();
                        string pmOut = reader["pm_time_out"]?.ToString();

                        if (!string.IsNullOrEmpty(amIn) && !string.IsNullOrEmpty(amOut))
                        {
                            total += DateTime.Parse(amOut) - DateTime.Parse(amIn);
                        }
                        if (!string.IsNullOrEmpty(pmIn) && !string.IsNullOrEmpty(pmOut))
                        {
                            total += DateTime.Parse(pmOut) - DateTime.Parse(pmIn);
                        }

                        // Save to DB
                        string update = "UPDATE employee_entry_logs SET total_hours = @total WHERE entry_id = @entryId";
                        using (var updateCmd = new SQLiteCommand(update, connection))
                        {
                            updateCmd.Parameters.AddWithValue("@total", total.TotalHours);
                            updateCmd.Parameters.AddWithValue("@entryId", entryId);
                            updateCmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }


        private void onStartup(object sender, EventArgs e)
        {
            // Load Emp names from Employee_demo
            LoadComboBoxOptions(cmbEmployeename, "SELECT emp_id, first_name || ' ' || middle_name || ' ' || last_name AS FullName FROM employees_demo ORDER BY FullName", "FullName", "emp_id");

        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            int empId = cmbEmployeename.SelectedValue([])
            RegisterTime(empId, "am_time_in");
            LoadEntryData();
        }

        private void btnTimeoutAM_Click(object sender, EventArgs e)
        {
            int empId = cmbEmployeename.SelectedIndex;
            RegisterTime(empId, "am_time_out");
            LoadEntryData();
        }

        private void btnTimeinPM_Click(object sender, EventArgs e)
        {
            int empId = cmbEmployeename.SelectedIndex;
            RegisterTime(empId, "pm_time_in");
            LoadEntryData();
        }

        private void btnTimeoutPM_Click(object sender, EventArgs e)
        {
            int empId = cmbEmployeename.SelectedIndex;
            RegisterTime(empId, "pm_time_out");
            LoadEntryData();
        }
    }
}
