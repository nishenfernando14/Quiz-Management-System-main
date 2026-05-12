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
    public partial class ViewResults : Form
    {
        public ViewResults()
        {
            InitializeComponent();
            Theme.Apply(this);
        }

        private void ViewResults_Load(object sender, EventArgs e)
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT u.Username, s.Name AS Subject, r.Score, r.TakenOn
                FROM QuizResults r
                JOIN Users u ON r.UserId = u.Id
                JOIN Subjects s ON r.SubjectId = s.Id", conn);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }
    }
}
