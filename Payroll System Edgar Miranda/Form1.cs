using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Payroll_System_Edgar_Miranda
{
    public partial class Form1 : Form
    {
        StartUI startUI = new StartUI();
        public Form1()
        {
            InitializeComponent();
        }
        private void submitBTN_Click(object sender, EventArgs e)
        {
            if (userTXT.Text == "admin" && passTXT.Text == "1234")
            {
                MainUI mainUI = new MainUI();
                
                startUI.Show();
                this.Hide();

                Console.WriteLine("Correct");
            }
            else {
                Console.WriteLine("Wrong!");
            }
        }

        private void onStartup(object sender, EventArgs e)
        {
            // When MainUI closes, also close this login form
            startUI.FormClosed += (s, args) => this.Close();
        }

        private void onExit(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
