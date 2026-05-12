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

    public partial class QuizForm : Form
    {
        int subjectId;
        int userId;
        int current = 0;
        int score = 0;
        int currentQuestionIndex = 0;
        List<QuestionModel> questions = new List<QuestionModel>();

        public QuizForm()
        {
            InitializeComponent();
            Theme.Apply(this);
        }

        public QuizForm(int userId, int subjectId)
        {
            InitializeComponent();
            this.userId = userId;
            this.subjectId = subjectId;
            Theme.Apply(this);
        }

        private void LoadQuestions()
        {
            questions.Clear();

            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT TOP 5 * FROM Questions WHERE SubjectId=@sid ORDER BY NEWID()", conn);
                cmd.Parameters.AddWithValue("@sid", subjectId);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    questions.Add(new QuestionModel
                    {
                        Id = (int)reader["Id"],
                        QuestionText = reader["QuestionText"].ToString(),
                        A = reader["OptionA"].ToString(),
                        B = reader["OptionB"].ToString(),
                        C = reader["OptionC"].ToString(),
                        D = reader["OptionD"].ToString(),
                        Correct = reader["CorrectOption"].ToString().ToUpper()
                    });
                }
            }

            
            if (questions.Count == 0)
            {
                ModernDialog.Show("No questions found for this subject.\nPlease contact the admin.", "Quiz Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close(); 
                return;
            }

           
            ShowNext();
        }
        private void ShowNext()
        {
            var q = questions[currentQuestionIndex];
            lblQuestion.Text = q.QuestionText;
            radioA.Text = "A. " + q.A;
            radioB.Text = "B. " + q.B;
            radioC.Text = "C. " + q.C;
            radioD.Text = "D. " + q.D;

            radioA.Checked = false;
            radioB.Checked = false;
            radioC.Checked = false;
            radioD.Checked = false;

        }

        private void SaveResult()
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO QuizResults(UserId, SubjectId, Score) VALUES (@uid, @sid, @s)", conn);
                cmd.Parameters.AddWithValue("@uid", userId);
                cmd.Parameters.AddWithValue("@sid", subjectId);
                cmd.Parameters.AddWithValue("@s", score);
                cmd.ExecuteNonQuery();
            }
        }

        private void radioD_CheckedChanged(object sender, EventArgs e)
        {

        }


        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentQuestionIndex >= questions.Count)
                return;

            string selected = "";

            if (radioA.Checked) selected = "A";
            else if (radioB.Checked) selected = "B";
            else if (radioC.Checked) selected = "C";
            else if (radioD.Checked) selected = "D";

            if (string.IsNullOrEmpty(selected))
            {
                ModernDialog.Show("Please select an answer.");
                return;
            }

            var current = questions[currentQuestionIndex];

            if (selected == current.Correct)
            {
                score++;
                ModernDialog.Show("Correct!", "Answer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                ModernDialog.Show($"Wrong! Correct answer is: {current.Correct}", "Answer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            
            current.UserSelected = selected;

            currentQuestionIndex++;

            if (currentQuestionIndex >= questions.Count)
            {
                SaveResult();
                ShowQuizSummary(); 
                this.Close();
            }
            else
            {
                ShowNext();
            }
        }

        private void QuizForm_Load(object sender, EventArgs e)
        {
            LoadQuestions();
        }


        private void ShowQuizSummary()
        {
            StringBuilder summary = new StringBuilder();
            summary.AppendLine("📋 Quiz Summary:");
            summary.AppendLine("--------------------------");

            foreach (var q in questions)
            {
                summary.AppendLine($"Q: {q.QuestionText}");
                summary.AppendLine($"Your Answer: {q.UserSelected}");
                summary.AppendLine($"Correct Answer: {q.Correct}");
                summary.AppendLine(q.UserSelected == q.Correct ? "✅ Correct\n" : "❌ Wrong\n");
            }

            ModernDialog.Show(summary.ToString(), "Quiz Summary", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            var confirm = ModernDialog.Show("Are you sure you want to exit the quiz? Your progress will be lost.","Exit Quiz",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                this.Hide();
                UserDashboard userDash = new UserDashboard(userId);
                userDash.FormClosed += (s, args) => this.Close();
                userDash.Show();
            }
            
        }


        private void QuizForm_FormClosing(object sender, FormClosingEventArgs e)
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
