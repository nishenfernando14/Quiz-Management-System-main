using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    public partial class UserDashboard : Form
    {
        public UserDashboard()
        {
            InitializeComponent();
            Theme.Apply(this);
        }

        private void UserDashboard_Load(object sender, EventArgs e)
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Subjects", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbSubjects.DataSource = dt;
                cmbSubjects.DisplayMember = "Name";
                cmbSubjects.ValueMember = "Id";
            }
        }

        private void btnStartQuiz_Click(object sender, EventArgs e)
        {
            int selectedSubjectId = Convert.ToInt32(cmbSubjects.SelectedValue);
            QuizForm quizForm = new QuizForm(userId, selectedSubjectId);
            quizForm.Show();
            this.Close();

        }


        int userId;
        public UserDashboard(int uid)
        {
            InitializeComponent();
            userId = uid;
            Theme.Apply(this);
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
        private void UserDashboard_FormClosing(object sender, FormClosingEventArgs e)
        {
            var result = ModernDialog.Show("Are you sure you want to quit the program?",
                                         "Confirm Exit",
                                         MessageBoxButtons.YesNo,
                                         MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                e.Cancel = true; 
            }
        }
    }
}
