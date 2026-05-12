using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    public partial class ManageSubjectsForm : Form
    {
        public ManageSubjectsForm()
        {
            InitializeComponent();
            Theme.Apply(this);
        }

        private void ManageSubjectsForm_Load(object sender, EventArgs e)
        {
            LoadSubjects();
        }

        private void LoadSubjects()
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Subjects", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string subjectName = txtSubject.Text.Trim();

            if (string.IsNullOrEmpty(subjectName))
            {
                ModernDialog.Show("Please enter a subject name.");
                return;
            }

            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();

                // Check if subject already exists
                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Subjects WHERE Name = @name", conn);
                checkCmd.Parameters.AddWithValue("@name", subjectName);
                int exists = (int)checkCmd.ExecuteScalar();

                if (exists > 0)
                {
                    ModernDialog.Show("Subject already exists.");
                    return;
                }

                // Add new subject
                SqlCommand insertCmd = new SqlCommand("INSERT INTO Subjects(Name) VALUES (@name)", conn);
                insertCmd.Parameters.AddWithValue("@name", subjectName);
                insertCmd.ExecuteNonQuery();

                ModernDialog.Show("Subject added successfully.");
                txtSubject.Clear();
                LoadSubjects();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string subjectName = txtSubject.Text.Trim();

            if (string.IsNullOrEmpty(subjectName))
            {
                ModernDialog.Show("Please enter a subject name to delete.");
                return;
            }

            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();

                // Check if subject exists
                SqlCommand checkCmd = new SqlCommand("SELECT Id FROM Subjects WHERE Name = @name", conn);
                checkCmd.Parameters.AddWithValue("@name", subjectName);
                object result = checkCmd.ExecuteScalar();

                if (result == null)
                {
                    ModernDialog.Show("Subject not found.");
                    return;
                }

                int subjectId = Convert.ToInt32(result);

                
                var confirm = ModernDialog.Show(
                    $"Are you sure you want to delete '{subjectName}'?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    try
                    {
                        SqlCommand deleteCmd = new SqlCommand("DELETE FROM Subjects WHERE Id = @id", conn);
                        deleteCmd.Parameters.AddWithValue("@id", subjectId);
                        deleteCmd.ExecuteNonQuery();

                        ModernDialog.Show("Subject deleted successfully.");
                        txtSubject.Clear();
                        LoadSubjects();
                    }
                    catch
                    {
                        ModernDialog.Show("Cannot delete. Subject is used in questions or results.");
                    }
                }
            }
        }
    }
}
