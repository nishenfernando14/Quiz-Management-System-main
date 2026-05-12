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
    public partial class AddQuestionForm : Form
    {
        public AddQuestionForm()
        {
            InitializeComponent();
            Theme.Apply(this);
        }

        private void AddQuestionForm_Load(object sender, EventArgs e)
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Subjects", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbSubject.DataSource = dt;
                cmbSubject.DisplayMember = "Name";
                cmbSubject.ValueMember = "Id";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string correct = txtCorrect.Text.Trim().ToUpper();
            if (!new[] { "A", "B", "C", "D" }.Contains(correct))
            {
                ModernDialog.Show("Correct answer must be one of A, B, C, or D.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtQuestion.Text))
            {
                ModernDialog.Show("Question text cannot be empty.");
                return;
            }

            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO Questions(SubjectId, QuestionText, OptionA, OptionB, OptionC, OptionD, CorrectOption) VALUES (@sid, @q, @a, @b, @c, @d, @ans)", conn);
                cmd.Parameters.AddWithValue("@sid", cmbSubject.SelectedValue);
                cmd.Parameters.AddWithValue("@q", txtQuestion.Text);
                cmd.Parameters.AddWithValue("@a", txtA.Text);
                cmd.Parameters.AddWithValue("@b", txtB.Text);
                cmd.Parameters.AddWithValue("@c", txtC.Text);
                cmd.Parameters.AddWithValue("@d", txtD.Text);
                cmd.Parameters.AddWithValue("@ans", txtCorrect.Text.ToUpper());
                cmd.ExecuteNonQuery();
                ModernDialog.Show("Question added.");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            var confirm = ModernDialog.Show("Are you sure you want to go back to the Admin Dashboard?\nUnsaved data will be lost.","Confirm Return",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                this.Hide();
                AdminDashboard adminDash = new AdminDashboard();
                adminDash.FormClosed += (s, args) => this.Close();
                adminDash.Show();
            }
        }
    }
}
