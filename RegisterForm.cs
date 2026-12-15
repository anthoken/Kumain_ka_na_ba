using System;
using System.Data.SQLite;
using System.Windows.Forms;
using MealMate.Data;

namespace MealMate
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
            if (cmbRole.Items.Count > 0)
            {
                cmbRole.SelectedIndex = 0;
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;
            string role = cmbRole.SelectedItem == null ? string.Empty : cmbRole.SelectedItem.ToString();

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword) ||
                string.IsNullOrWhiteSpace(role))
            {
                MessageBox.Show("Fill in all fields.", "MealMate",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.", "MealMate",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmPassword.Focus();
                txtConfirmPassword.SelectAll();
                return;
            }

            try
            {
                using (SQLiteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    using (SQLiteCommand checkCommand = new SQLiteCommand(
                        "SELECT COUNT(*) FROM Users WHERE LOWER(Name) = LOWER(@Name);", connection))
                    {
                        checkCommand.Parameters.AddWithValue("@Name", name);
                        long existingCount = Convert.ToInt64(checkCommand.ExecuteScalar());

                        if (existingCount > 0)
                        {
                            MessageBox.Show("Name must be unique. Please choose a different name.", "MealMate",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtName.Focus();
                            txtName.SelectAll();
                            return;
                        }
                    }

                    using (SQLiteCommand insertCommand = new SQLiteCommand(
                        "INSERT INTO Users (Name, PasswordHash, Role) VALUES (@Name, @PasswordHash, @Role);", connection))
                    {
                        insertCommand.Parameters.AddWithValue("@Name", name);
                        insertCommand.Parameters.AddWithValue("@PasswordHash", DatabaseHelper.HashPassword(password));
                        insertCommand.Parameters.AddWithValue("@Role", role);
                        insertCommand.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Account created successfully. You can now log in.", "MealMate",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("A database error occurred while creating the account.\n\n" + ex.Message,
                    "MealMate - Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lnkBackToLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
        }
    }
}
