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

namespace Payroll_System_Edgar_Miranda
{
    public partial class PayslipGen : Form
    {
        private bool fieldsEnabled = false; // track the current state
        private int selectedEmpId = -1; // store the selected employee ID
        private int monthlyIncome = 0;
        private string connectionString = "Data Source=payroll.db;Version=3;";
        public PayslipGen()
        {
            InitializeComponent();
            LoadEmployees();
        }
        private void LoadEmployees()
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (var adapter = new SQLiteDataAdapter("SELECT first_name, middle_name, last_name, rate_per_day, position_name FROM employees_demo", connection))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    datagridviewEmp.DataSource = dt;
                }
            }
        }

        private void CellContentClickDB(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void calculateIncome()
        {
            monthlyIncome = Convert.ToInt32(txtMonthlyIncome.Text);
            int SSS = 0;
            int Philheahlth = 0;
            int Pagibig = 200;

            if (monthlyIncome > 34750)
            {
                SSS = 1750;
            }
            else
            {
                SSS = (int)(monthlyIncome * 0.05);
            }
            if (monthlyIncome > 100000)
            {
                Philheahlth = 2500;
            }
            else
            {
                Philheahlth = (int)(monthlyIncome * 0.05 / 2);
            }

            int TotalContri = SSS + Philheahlth + Pagibig;
            int TaxableIncome = monthlyIncome - TotalContri;

            txtSSS.Text = SSS.ToString();
            txtPhilhealth.Text = Philheahlth.ToString();
            txtPagibig.Text = Pagibig.ToString();
            txtTotalContri.Text = TotalContri.ToString();
            txtTaxableIncome.Text = TaxableIncome.ToString();

            double netPayafterTax = 0;
            double withHoldingTax = 0;
            if(TaxableIncome > 0 && TaxableIncome <= 20833) //If the monthly salary is 15k below. It is tax exempted. MONTHLY BRACKET 1
            {
                withHoldingTax = 0;
                double totalIncometax = 0;
                netPayafterTax = monthlyIncome - totalIncometax;
                txtIncometax.Text = totalIncometax.ToString();
                txtNetpayafterTax.Text = netPayafterTax.ToString();

                double totalDeductions = TotalContri + totalIncometax;
                txtTotalDeduct.Text = totalDeductions.ToString();

                double netpayafterDeduct = monthlyIncome - totalDeductions;
                txtNetpayAfterDeduct.Text = netpayafterDeduct.ToString();
            } else if (TaxableIncome >= 20833 && TaxableIncome <= 33332) // MONTHLY BRACKET 2. 20,833k to 33,332k
            {
                withHoldingTax = 0;
                double computation = (TaxableIncome - 20833) * 0.15; //Change this one per month.
                double totalIncometax = withHoldingTax + computation;
                netPayafterTax = monthlyIncome - totalIncometax;
                txtIncometax.Text = totalIncometax.ToString();
                txtNetpayafterTax.Text = netPayafterTax.ToString();

                double totalDeductions = TotalContri + totalIncometax;
                txtTotalDeduct.Text = totalDeductions.ToString();

                double netpayafterDeduct = monthlyIncome - totalDeductions;
                txtNetpayAfterDeduct.Text = netpayafterDeduct.ToString();
            } else if (TaxableIncome >= 33333 && TaxableIncome <= 66666) // MONTHLY BRACKET 3. 33,333k to 66,666k
            {
                withHoldingTax = 1875.00;
                double computation = (TaxableIncome - 33333) * 0.20; //Change this one per month.
                double totalIncometax = withHoldingTax + computation;
                Console.WriteLine(computation.ToString());
                Console.WriteLine(totalIncometax.ToString());
                netPayafterTax = monthlyIncome - totalIncometax;
                txtIncometax.Text = totalIncometax.ToString();
                txtNetpayafterTax.Text = netPayafterTax.ToString();

                double totalDeductions = TotalContri + totalIncometax;
                txtTotalDeduct.Text = totalDeductions.ToString();

                double netpayafterDeduct = monthlyIncome - totalDeductions;
                txtNetpayAfterDeduct.Text = netpayafterDeduct.ToString();
            }
            else if (TaxableIncome >= 66667 && TaxableIncome <= 166666) // MONTHLY BRACKET 4. 66,667k to 166,666k
            {
                withHoldingTax = 8541.80;
                double computation = (TaxableIncome - 66667) * 0.25; //Change this one per month.
                double totalIncometax = withHoldingTax + computation;
                Console.WriteLine(computation.ToString());
                Console.WriteLine(totalIncometax.ToString());
                netPayafterTax = monthlyIncome - totalIncometax;
                txtIncometax.Text = totalIncometax.ToString();
                txtNetpayafterTax.Text = netPayafterTax.ToString();

                double totalDeductions = TotalContri + totalIncometax;
                txtTotalDeduct.Text = totalDeductions.ToString();

                double netpayafterDeduct = monthlyIncome - totalDeductions;
                txtNetpayAfterDeduct.Text = netpayafterDeduct.ToString();
            }
            else if (TaxableIncome >= 166667 && TaxableIncome <= 666666) // MONTHLY BRACKET 5. 166,667k to 666,666k
            {
                withHoldingTax = 33541.80;
                double computation = (TaxableIncome - 166667) * 0.30; //Change this one per month.
                double totalIncometax = withHoldingTax + computation;
                Console.WriteLine(computation.ToString());
                Console.WriteLine(totalIncometax.ToString());
                netPayafterTax = monthlyIncome - totalIncometax;
                txtIncometax.Text = totalIncometax.ToString();
                txtNetpayafterTax.Text = netPayafterTax.ToString();

                double totalDeductions = TotalContri + totalIncometax;
                txtTotalDeduct.Text = totalDeductions.ToString();

                double netpayafterDeduct = monthlyIncome - totalDeductions;
                txtNetpayAfterDeduct.Text = netpayafterDeduct.ToString();
            }
            else if (TaxableIncome >= 666667) // MONTHLY BRACKET 6. 666,667k and above
            {
                withHoldingTax = 183541.80;
                double computation = (TaxableIncome - 666667) * 0.35; //Change this one per month.
                double totalIncometax = withHoldingTax + computation;
                Console.WriteLine(computation.ToString());
                Console.WriteLine(totalIncometax.ToString());
                netPayafterTax = monthlyIncome - totalIncometax;
                txtIncometax.Text = totalIncometax.ToString();
                txtNetpayafterTax.Text = netPayafterTax.ToString();

                double totalDeductions = TotalContri + totalIncometax;
                txtTotalDeduct.Text = totalDeductions.ToString();

                double netpayafterDeduct = monthlyIncome - totalDeductions;
                txtNetpayAfterDeduct.Text = netpayafterDeduct.ToString();
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            calculateIncome();
        }
    }
}
