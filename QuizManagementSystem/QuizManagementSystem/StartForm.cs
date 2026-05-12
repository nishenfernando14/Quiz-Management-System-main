using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    public partial class StartForm : Form
    {
        public StartForm()
        {
            InitializeComponent();
            Theme.Apply(this);
        }

        private void btnStart1_Click(object sender, EventArgs e)
        {
            this.Hide(); // Hide Start Form
            LoginForm loginForm = new LoginForm();
            loginForm.FormClosed += (s, args) => this.Close(); 
            loginForm.Show();
        }

        private void StartForm_Load(object sender, EventArgs e)
        {

        }


        private void StartForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            var result = ModernDialog.Show("Are you sure you want to quit the program?",
                                         "Exit",
                                         MessageBoxButtons.YesNo,
                                         MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
