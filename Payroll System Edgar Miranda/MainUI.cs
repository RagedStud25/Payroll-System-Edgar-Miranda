using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace Payroll_System_Edgar_Miranda
{
    public partial class MainUI : Form
    {
        private bool fieldsEnabled = false; // track the current state
        private int selectedEmpId = -1; // store the selected employee ID
        private string connectionString = "Data Source=payroll.db;Version=3;";
        public MainUI()
        {
            InitializeComponent();
            CreateDatabase();
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (var adapter = new SQLiteDataAdapter("SELECT * FROM employees_demo", connection))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    datagridviewEmp.DataSource = dt;
                }
            }
        }

        private void CreateDatabase()
        {
            string createTable = @"
         PRAGMA foreign_keys = ON;

        CREATE TABLE IF NOT EXISTS employees_demo (
            emp_id INTEGER PRIMARY KEY AUTOINCREMENT,
            first_name TEXT,
            middle_name TEXT,
            last_name TEXT,
            sex TEXT,
            civil_status TEXT,
            address TEXT,
            birth_date DATE,
            department_name TEXT,
            position_name TEXT,
            rate_per_day REAL,
            status_of_appointment TEXT,
            status TEXT,
            sss_number TEXT,
            philhealth_number TEXT,
            pagibig_number TEXT,
            UNIQUE (first_name, last_name, middle_name, birth_date)
        );

        CREATE TABLE IF NOT EXISTS employee_entry_logs (
            entry_id INTEGER PRIMARY KEY AUTOINCREMENT,
            emp_id INTEGER NOT NULL,
            log_date DATE NOT NULL,
            am_time_in TEXT,
            am_time_out TEXT,
            pm_time_in TEXT,
            pm_time_out TEXT,
            total_hours REAL,
            FOREIGN KEY (emp_id) REFERENCES employees_demo(emp_id)
        );

    ";

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (var command = new SQLiteCommand(createTable, connection))
                {
                    command.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Merged database initialized successfully!");
        }

        private void InsertEmployee()
        {
            string insertQuery = @"
        INSERT INTO employees_demo
        (first_name, middle_name, last_name, sex, civil_status, address, birth_date, 
         department_name, position_name, rate_per_day, 
         status_of_appointment, status, sss_number, philhealth_number, pagibig_number)
        VALUES
        (@FirstName, @MiddleName, @LastName, @Sex, @CivilStatus, @Address, @BirthDate,
         @DeptName, @PositionName, @RatePerDay,
         @StatusOfApp, @Status, @sss_number, @philhealth_number, @pagibig_number);
    ";

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (var command = new SQLiteCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("@FirstName", txtFirstname.Text);
                    command.Parameters.AddWithValue("@MiddleName", txtMiddlename.Text);
                    command.Parameters.AddWithValue("@LastName", txtLastname.Text);
                    command.Parameters.AddWithValue("@Sex", cmbSex.SelectedItem.ToString());
                    command.Parameters.AddWithValue("@CivilStatus", cmbCivilStatus.SelectedItem.ToString());
                    command.Parameters.AddWithValue("@Address", txtAddress.Text);
                    command.Parameters.AddWithValue("@BirthDate", dtpBirthDate.Value.ToString("yyyy-MM-dd"));
                    command.Parameters.AddWithValue("@DeptName", cmbDepartment.Text);
                    command.Parameters.AddWithValue("@PositionName", cmbDesignation.Text);
                    command.Parameters.AddWithValue("@RatePerDay", cmbRatePerDay.Text);
                    command.Parameters.AddWithValue("@StatusOfApp", cmbStatusOfApp.Text);
                    command.Parameters.AddWithValue("@Status", cmbEmployeeStatus.Text);
                    command.Parameters.AddWithValue("@sss_number", txtSSSnumber.Text);
                    command.Parameters.AddWithValue("@philhealth_number", txtPhilhealthNumber.Text);
                    command.Parameters.AddWithValue("@pagibig_number", txtPagibignumber.Text);


                    command.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Employee added successfully!");
        }


        private void btn_Insert_Click(object sender, EventArgs e)
        {
            // Check all textboxes inside the form
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TextBox && string.IsNullOrWhiteSpace(ctrl.Text))
                {
                    MessageBox.Show("Please fill in all fields before adding the employee.",
                                    "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // stop here if a textbox is empty
                }
            }

            // check all ComboBoxes
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is ComboBox && string.IsNullOrWhiteSpace(((ComboBox)ctrl).Text))
                {
                    MessageBox.Show("Please select or type a value in all dropdowns.",
                                    "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            try
            {
                // If all fields are filled, insert the employee
                InsertEmployee();
                LoadEmployees();
                // Load Department names
                LoadComboBoxOptions(cmbDepartment, "SELECT DISTINCT department_name FROM employees_demo", "department_name");
                // Load Job position names
                LoadComboBoxOptions(cmbDesignation, "SELECT DISTINCT position_name FROM employees_demo", "position_name");
                // Load Status of Appointment
                LoadComboBoxOptions(cmbStatusOfApp, "SELECT DISTINCT status_of_appointment FROM employees_demo", "status_of_appointment");
                // Load Job status
                LoadComboBoxOptions(cmbEmployeeStatus, "SELECT DISTINCT status FROM employees_demo", "status");
            }
            catch (SQLiteException ex)
            {
                if (ex.ResultCode == SQLiteErrorCode.Constraint)
                {
                    MessageBox.Show("Duplicate employee entry detected.",
                                    "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            } 

            }

        private void btnTogglefields_Click(object sender, EventArgs e)
        {
            fieldsEnabled = !fieldsEnabled; // flip the state (true ↔ false)
            EnableAllInputs(this, fieldsEnabled);

            // Update button text depending on state
            btnTogglefields.Text = fieldsEnabled ? "Lock Fields" : "Enable Editing";
        }
        private void EnableAllInputs(Control parent, bool enable)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is TextBox)
                {
                    ((TextBox)ctrl).Enabled = enable;
                }
                else if (ctrl is ComboBox)
                {
                    ((ComboBox)ctrl).Enabled = enable;
                }
                else if (ctrl is DateTimePicker)
                {
                    ((DateTimePicker)ctrl).Enabled = enable;
                }

                if (ctrl.HasChildren)
                {
                    EnableAllInputs(ctrl, enable);
                }
            }
        }

        private void CellContentClickDB(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                DataGridViewRow row = datagridviewEmp.Rows[e.RowIndex];
                // Get EmpID
                selectedEmpId = Convert.ToInt32(row.Cells[0].Value);

                txtEmployeeID.Text = row.Cells[0].Value.ToString();
                txtLastname.Text = row.Cells[3].Value.ToString();
                txtFirstname.Text = row.Cells[1].Value.ToString();
                txtMiddlename.Text = row.Cells[2].Value.ToString();
                cmbSex.Text = row.Cells[4].Value.ToString();
                dtpBirthDate.Value = Convert.ToDateTime(row.Cells[7].Value);
                cmbCivilStatus.Text = row.Cells[5].Value.ToString();
                cmbDepartment.Text = row.Cells[8].Value.ToString();
                txtAddress.Text = row.Cells[6].Value.ToString();
                cmbDesignation.Text = row.Cells[9].Value.ToString();
                cmbEmployeeStatus.Text = row.Cells[12].Value.ToString();
                txtSSSnumber.Text = row.Cells[13].Value.ToString();
                txtPhilhealthNumber.Text = row.Cells[14].Value.ToString();
                txtPagibignumber.Text = row.Cells[15].Value.ToString();
                cmbRatePerDay.Text = row.Cells[10].Value.ToString();
                cmbStatusOfApp.Text = row.Cells[11].Value.ToString();
            } catch(Exception)
            {
                MessageBox.Show("There is no data to show yet.");
            }
        }

        private void UpdateEmployee()
        {
            try {
                if (selectedEmpId == -1)
                {
                    MessageBox.Show("Please select an employee to update.", "No Selection",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string query = @"UPDATE employees_demo
                         SET first_name = @first_name,
                             middle_name = @middle_name,
                             last_name = @last_name,
                             sex = @sex,
                             civil_status = @civil_status,
                             address = @address,
                             birth_date = @birth_date,
                             department_name = @department_name,
                             position_name = @position_name,
                             rate_per_day = @rate_per_day,
                             status_of_appointment = @status_of_appointment,
                             status = @status,
                             sss_number = @sss_number,
                             philhealth_number = @philhealth_number,
                             pagibig_number = @pagibig_number
                         WHERE emp_id = @emp_id";

                    using (var cmd = new SQLiteCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@first_name", txtFirstname.Text);
                        cmd.Parameters.AddWithValue("@middle_name", txtMiddlename.Text);
                        cmd.Parameters.AddWithValue("@last_name", txtLastname.Text);
                        cmd.Parameters.AddWithValue("@sex", cmbSex.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@civil_status", cmbCivilStatus.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@address", txtAddress.Text);
                        cmd.Parameters.AddWithValue("@birth_date", dtpBirthDate.Value.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@department_name", cmbDepartment.Text);
                        cmd.Parameters.AddWithValue("@position_name", cmbDesignation.Text);
                        cmd.Parameters.AddWithValue("@rate_per_day", cmbRatePerDay.Text);
                        cmd.Parameters.AddWithValue("@status_of_appointment", cmbStatusOfApp.Text);
                        cmd.Parameters.AddWithValue("@status", cmbEmployeeStatus.Text);
                        cmd.Parameters.AddWithValue("@sss_number", txtSSSnumber.Text);
                        cmd.Parameters.AddWithValue("@philhealth_number", txtPhilhealthNumber.Text);
                        cmd.Parameters.AddWithValue("@pagibig_number", txtPagibignumber.Text);
                        cmd.Parameters.AddWithValue("@emp_id", selectedEmpId);

                        cmd.ExecuteNonQuery();
                    }
                    // Load Department names
                    LoadComboBoxOptions(cmbDepartment, "SELECT DISTINCT department_name FROM employees_demo", "department_name");
                    // Load Job position names
                    LoadComboBoxOptions(cmbDesignation, "SELECT DISTINCT position_name FROM employees_demo", "position_name");
                    // Load Status of Appointment
                    LoadComboBoxOptions(cmbStatusOfApp, "SELECT DISTINCT status_of_appointment FROM employees_demo", "status_of_appointment");
                    // Load Job status
                    LoadComboBoxOptions(cmbEmployeeStatus, "SELECT DISTINCT status FROM employees_demo", "status");
                }

                MessageBox.Show("Employee updated successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadEmployees(); // refresh the DataGridView
            }
            catch (SQLiteException ex)
            {
                if (ex.ResultCode == SQLiteErrorCode.Constraint)
                {
                    MessageBox.Show("Duplicate employee entry detected.",
                                    "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void DeleteEmployee(int empId)
        {
            var confirmResult = MessageBox.Show("Are you sure you want to delete this employee?",
                                                 "Confirm Delete",
                                                 MessageBoxButtons.YesNo,
                                                 MessageBoxIcon.Warning);
            if (confirmResult == DialogResult.Yes)
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string query = "DELETE FROM employees_demo WHERE emp_id = @emp_id";
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@emp_id", empId);
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Employee deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadEmployees(); // refresh DataGridView
            }
        }


        private void LoadComboBoxOptions(ComboBox comboBox, string query, string columnName)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    comboBox.Items.Clear();
                    while (reader.Read())
                    {
                        comboBox.Items.Add(reader[columnName].ToString());
                    }
                }
            }
        }

        private void onStartup(object sender, EventArgs e)
        {
            // Load Department names
            LoadComboBoxOptions(cmbDepartment, "SELECT DISTINCT department_name FROM employees_demo", "department_name");
            // Load Job position names
            LoadComboBoxOptions(cmbDesignation, "SELECT DISTINCT position_name FROM employees_demo", "position_name");
            // Load Status of Appointment
            LoadComboBoxOptions(cmbStatusOfApp, "SELECT DISTINCT status_of_appointment FROM employees_demo", "status_of_appointment");
            // Load Job status
            LoadComboBoxOptions(cmbEmployeeStatus, "SELECT DISTINCT status FROM employees_demo", "status");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            UpdateEmployee();
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            selectedEmpId = -1;
            txtEmployeeID.Text = "";
            txtLastname.Text = "";
            txtFirstname.Text = "";
            txtMiddlename.Text = "";
            cmbSex.Text = "";
            dtpBirthDate.Value = DateTime.Today;
            cmbCivilStatus.Text = "";
            cmbDepartment.Text = "";
            txtAddress.Text = "";
            cmbDesignation.Text = "";
            cmbEmployeeStatus.Text = "";
            txtSSSnumber.Text = "";
            txtPhilhealthNumber.Text = "";
            txtPagibignumber.Text = "";
            cmbRatePerDay.Text = "";
            cmbStatusOfApp.Text = "";
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedEmpId == -1)
            {
                MessageBox.Show("Please select an employee to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);    
            }
            else
            {
                DeleteEmployee(selectedEmpId);
            }
        }

        private void btnPayslipGen_Click(object sender, EventArgs e)
        {
            //PayslipGen payslip = new PayslipGen();
            //payslip.ShowDialog();
        }

        private void btnEmpInfo_Click(object sender, EventArgs e)
        {

        }
    }




}
