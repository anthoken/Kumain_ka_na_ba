using System;
using System.Data.SQLite;
using System.Windows.Forms;
using MealMate.Data;

namespace MealMate
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Fill in all fields.", "MealMate",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userId;
            string name;
            string role;

            try
            {
                using (SQLiteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string sql = "SELECT Id, Name, Role FROM Users WHERE LOWER(Name) = LOWER(@Name) AND PasswordHash = @PasswordHash LIMIT 1;";
                    using (SQLiteCommand command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Name", username);
                        command.Parameters.AddWithValue("@PasswordHash", DatabaseHelper.HashPassword(password));

                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show("Invalid login.", "MealMate",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                                txtPassword.Clear();
                                txtPassword.Focus();
                                return;
                            }

                            userId = Convert.ToInt32(reader["Id"]);
                            name = reader["Name"].ToString();
                            role = reader["Role"].ToString();
                        }
                    }
                }
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("A database error occurred while logging in.\n\n" + ex.Message,
                    "MealMate - Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("A database error occurred while logging in.\n\n" + ex.Message,
                    "MealMate - Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                txtPassword.Clear();
                this.Hide();
                using (MainForm mainForm = new MainForm(userId, name, role))
                {
                    mainForm.ShowDialog();
                }
                this.Show();
                txtUsername.Focus();
            }
            catch (Exception ex)
            {
                this.Show();
                MessageBox.Show("Something went wrong while opening the next screen.\n\n" + ex.Message,
                    "MealMate", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUsername.Focus();
            }
        }

        private void lnkCreateAccount_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (RegisterForm registerForm = new RegisterForm())
            {
                this.Hide();
                registerForm.ShowDialog();
                this.Show();
                txtUsername.Focus();
            }
        }
    }
}
