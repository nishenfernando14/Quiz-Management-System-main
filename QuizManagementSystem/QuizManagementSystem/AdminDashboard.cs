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
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();
            Theme.Apply(this);
        }


        int userId;

        public AdminDashboard(int uid)
        {
            InitializeComponent();
            userId = uid;
            Theme.Apply(this);
        }


        private void AdminDashboard_Load(object sender, EventArgs e)
        {

        }

        private void btnAddQuestion_Click(object sender, EventArgs e)
        {
            AddQuestionForm addForm = new AddQuestionForm();
            addForm.Show();
            this.Close();
        }

        private void btnViewUsers_Click(object sender, EventArgs e)
        {
            ViewUsersForm usersForm = new ViewUsersForm();
            usersForm.ShowDialog();
        }

        private void btnViewResults_Click(object sender, EventArgs e)
        {
            ViewResults resultsForm = new ViewResults();
            resultsForm.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var result = ModernDialog.Show("Are you sure you want to logout?","Confirm Logout",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Hide();
                LoginForm loginForm = new LoginForm();
                loginForm.FormClosed += (s, args) => this.Close();
                loginForm.Show();
            }
           
        }
       
        private void AdminDashboard_FormClosing(object sender, FormClosingEventArgs e)
        {
            var result = ModernDialog.Show("Are you sure you want to quit the program?","Confirm Exit",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                e.Cancel = true; 
            }
        }

        private void btnManageSubjects_Click(object sender, EventArgs e)
        {
            ManageSubjectsForm form = new ManageSubjectsForm();
            form.ShowDialog();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
