using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assignment4_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string userId = txtUserId.Text;
            string password = txtPassword.Text;

            if(userId == "Teacher" && password == "Admin")
            {
                MessageBox.Show("Login successful!");

                StudentForm studentForm = new StudentForm();

                this.Hide();

                studentForm.ShowDialog();
                this.Show();

                txtPassword.Clear();
            }
            else
            {
                MessageBox.Show("Invalid user ID or password",
                    "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);

               txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }
    }
}
