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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            Theme.Apply(this);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (username == "" || password == "")
            {
                ModernDialog.Show("Please enter both username and password.");
                return;
            }

            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Users WHERE Username=@u AND Password=@p", conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    int userId = Convert.ToInt32(reader["Id"]);
                    bool isAdmin = Convert.ToBoolean(reader["IsAdmin"]);

                    ModernDialog.Show("Login successful!");

                    this.Hide(); // Hide login form

                    if (isAdmin)
                    {
                        AdminDashboard adminForm = new AdminDashboard(userId);
                        adminForm.Show();
                    }
                    else
                    {
                        UserDashboard userForm = new UserDashboard(userId);
                        userForm.Show();
                    }
                }
                else
                {
                    ModernDialog.Show("Invalid username or password.");
                }
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO Users(Username, Password, IsAdmin) VALUES (@u, @p, 0)", conn);
                cmd.Parameters.AddWithValue("@u", txtUsername.Text);
                cmd.Parameters.AddWithValue("@p", txtPassword.Text);
                try
                {
                    cmd.ExecuteNonQuery();
                    ModernDialog.Show("User registered");
                }
                catch
                {
                    ModernDialog.Show("Username exists");
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            StartForm startForm = new StartForm();
            startForm.FormClosed += (s, args) => this.Close(); 
            startForm.Show();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }


        private void LogiinForm_FormClosing(object sender, FormClosingEventArgs e)
        {

        }
    }
}
