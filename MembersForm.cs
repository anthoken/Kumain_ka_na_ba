using System;
using System.Data.SQLite;
using System.Windows.Forms;
using MealMate.Data;

namespace MealMate
{
    public partial class MembersForm : Form
    {
        private readonly int _currentUserId;
        private int _selectedUserId;

        public string UpdatedCurrentUserName { get; private set; }
        public string UpdatedCurrentUserRole { get; private set; }
        public bool CurrentUserUpdated { get; private set; }

        public MembersForm(int currentUserId)
        {
            _currentUserId = currentUserId;
            InitializeComponent();
        }

        private void MembersForm_Load(object sender, EventArgs e)
        {
            LoadMembers();
        }

        private void LoadMembers()
        {
            try
            {
                dgvMembers.Rows.Clear();

                using (SQLiteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string sql = "SELECT Id, Name, Role FROM Users ORDER BY Name COLLATE NOCASE;";
                    using (SQLiteCommand command = new SQLiteCommand(sql, connection))
                    {
                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int id = Convert.ToInt32(reader["Id"]);
                                string name = reader["Name"] == DBNull.Value ? string.Empty : reader["Name"].ToString();
                                string role = reader["Role"] == DBNull.Value ? string.Empty : reader["Role"].ToString();
                                dgvMembers.Rows.Add(id, name, role);
                            }
                        }
                    }
                }

                dgvMembers.ClearSelection();
                _selectedUserId = 0;
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("A database error occurred while loading family members.\n\n" + ex.Message,
                    "MealMate", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong while loading family members.\n\n" + ex.Message,
                    "MealMate", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvMembers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvMembers.Rows.Count)
            {
                return;
            }

            DataGridViewRow row = dgvMembers.Rows[e.RowIndex];
            _selectedUserId = ToInt(row.Cells[colId.Name].Value);
            txtName.Text = Convert.ToString(row.Cells[colNames.Name].Value);
            string role = Convert.ToString(row.Cells[colRole.Name].Value);
            chkCook.Checked = string.Equals(role, "Cook", StringComparison.OrdinalIgnoreCase);
            txtPassword.Clear(); // never show real password
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string password = txtPassword.Text;
            string role = chkCook.Checked ? "Cook" : "Member";

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please fill in all fields.", "MealMate",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SQLiteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    if (NameExists(connection, name, 0))
                    {
                        MessageBox.Show("That name is already taken.", "MealMate",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtName.Focus();
                        txtName.SelectAll();
                        return;
                    }

                    string sql = "INSERT INTO Users (Name, PasswordHash, Role) VALUES (@Name, @PasswordHash, @Role);";
                    using (SQLiteCommand command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Name", name);
                        command.Parameters.AddWithValue("@PasswordHash", DatabaseHelper.HashPassword(password));
                        command.Parameters.AddWithValue("@Role", role);
                        command.ExecuteNonQuery();
                    }
                }

                LoadMembers();
                ClearInputs();
                MessageBox.Show("Member added.", "MealMate",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("A database error occurred while adding the member.\n\n" + ex.Message,
                    "MealMate", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong while adding the member.\n\n" + ex.Message,
                    "MealMate", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveEdit_Click(object sender, EventArgs e)
        {
            if (_selectedUserId <= 0)
            {
                MessageBox.Show("Please select a member first.", "MealMate",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = txtName.Text.Trim();
            string password = txtPassword.Text;
            string role = chkCook.Checked ? "Cook" : "Member";

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please fill in all fields.", "MealMate",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SQLiteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    if (NameExists(connection, name, _selectedUserId))
                    {
                        MessageBox.Show("That name is already taken.", "MealMate",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtName.Focus();
                        txtName.SelectAll();
                        return;
                    }

                    // If password is blank, keep existing password hash.
                    if (string.IsNullOrWhiteSpace(password))
                    {
                        string sql = "UPDATE Users SET Name = @Name, Role = @Role WHERE Id = @Id;";
                        using (SQLiteCommand command = new SQLiteCommand(sql, connection))
                        {
                            command.Parameters.AddWithValue("@Name", name);
                            command.Parameters.AddWithValue("@Role", role);
                            command.Parameters.AddWithValue("@Id", _selectedUserId);
                            command.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        string sql = "UPDATE Users SET Name = @Name, PasswordHash = @PasswordHash, Role = @Role WHERE Id = @Id;";
                        using (SQLiteCommand command = new SQLiteCommand(sql, connection))
                        {
                            command.Parameters.AddWithValue("@Name", name);
                            command.Parameters.AddWithValue("@PasswordHash", DatabaseHelper.HashPassword(password));
                            command.Parameters.AddWithValue("@Role", role);
                            command.Parameters.AddWithValue("@Id", _selectedUserId);
                            command.ExecuteNonQuery();
                        }
                    }
                }

                if (_selectedUserId == _currentUserId)
                {
                    CurrentUserUpdated = true;
                    UpdatedCurrentUserName = name;
                    UpdatedCurrentUserRole = role;
                }

                LoadMembers();
                SelectUserInGrid(_selectedUserId);
                txtPassword.Clear();
                MessageBox.Show("Member updated.", "MealMate",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("A database error occurred while updating the member.\n\n" + ex.Message,
                    "MealMate", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong while updating the member.\n\n" + ex.Message,
                    "MealMate", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedUserId <= 0)
            {
                MessageBox.Show("Please select a member first.", "MealMate",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_selectedUserId == _currentUserId)
            {
                MessageBox.Show("You can't delete the account you are logged in with.", "MealMate",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedName = txtName.Text.Trim();
            if (string.IsNullOrWhiteSpace(selectedName))
            {
                selectedName = "this member";
            }

            try
            {
                using (SQLiteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string selectedRole = GetUserRole(connection, _selectedUserId);
                    if (string.Equals(selectedRole, "Cook", StringComparison.OrdinalIgnoreCase) && GetCookCount(connection) <= 1)
                    {
                        MessageBox.Show("You can't delete the last remaining cook.", "MealMate",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    DialogResult confirm = MessageBox.Show(
                        "Delete " + selectedName + "? This also removes their meal logs.",
                        "MealMate",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (confirm != DialogResult.Yes)
                    {
                        return;
                    }

                    using (SQLiteTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // Remove dependent rows explicitly (safe regardless of FK pragma behavior).
                            using (SQLiteCommand deleteLogs = new SQLiteCommand(
                                "DELETE FROM MealLogs WHERE UserId = @Id;", connection, transaction))
                            {
                                deleteLogs.Parameters.AddWithValue("@Id", _selectedUserId);
                                deleteLogs.ExecuteNonQuery();
                            }

                            // Keep menus safe for FK: reassign menus created by this user to current logged-in user.
                            using (SQLiteCommand reassignMenus = new SQLiteCommand(
                                "UPDATE Menus SET CookId = @CurrentUserId WHERE CookId = @Id;", connection, transaction))
                            {
                                reassignMenus.Parameters.AddWithValue("@CurrentUserId", _currentUserId);
                                reassignMenus.Parameters.AddWithValue("@Id", _selectedUserId);
                                reassignMenus.ExecuteNonQuery();
                            }

                            using (SQLiteCommand deleteUser = new SQLiteCommand(
                                "DELETE FROM Users WHERE Id = @Id;", connection, transaction))
                            {
                                deleteUser.Parameters.AddWithValue("@Id", _selectedUserId);
                                deleteUser.ExecuteNonQuery();
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            try { transaction.Rollback(); } catch { }
                            throw;
                        }
                    }
                }

                LoadMembers();
                ClearInputs();
                MessageBox.Show("Member deleted.", "MealMate",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("A database error occurred while deleting the member.\n\n" + ex.Message,
                    "MealMate", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong while deleting the member.\n\n" + ex.Message,
                    "MealMate", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private static bool NameExists(SQLiteConnection connection, string name, int excludeUserId)
        {
            string sql = "SELECT COUNT(*) FROM Users WHERE LOWER(Name) = LOWER(@Name) AND Id <> @ExcludeId;";
            using (SQLiteCommand command = new SQLiteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Name", name);
                command.Parameters.AddWithValue("@ExcludeId", excludeUserId);
                long count = Convert.ToInt64(command.ExecuteScalar());
                return count > 0;
            }
        }

        private static string GetUserRole(SQLiteConnection connection, int userId)
        {
            string sql = "SELECT Role FROM Users WHERE Id = @Id LIMIT 1;";
            using (SQLiteCommand command = new SQLiteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Id", userId);
                object value = command.ExecuteScalar();
                return value == null || value == DBNull.Value ? string.Empty : Convert.ToString(value);
            }
        }

        private static int GetCookCount(SQLiteConnection connection)
        {
            string sql = "SELECT COUNT(*) FROM Users WHERE Role = 'Cook';";
            using (SQLiteCommand command = new SQLiteCommand(sql, connection))
            {
                object value = command.ExecuteScalar();
                return value == null || value == DBNull.Value ? 0 : Convert.ToInt32(value);
            }
        }

        private void SelectUserInGrid(int userId)
        {
            dgvMembers.ClearSelection();
            foreach (DataGridViewRow row in dgvMembers.Rows)
            {
                if (ToInt(row.Cells[colId.Name].Value) == userId)
                {
                    row.Selected = true;
                    if (row.Cells.Count > 1)
                    {
                        dgvMembers.CurrentCell = row.Cells[colNames.Name];
                    }
                    _selectedUserId = userId;
                    return;
                }
            }
        }

        private void ClearInputs()
        {
            _selectedUserId = 0;
            txtName.Clear();
            txtPassword.Clear();
            chkCook.Checked = false;
            dgvMembers.ClearSelection();
            txtName.Focus();
        }

        private static int ToInt(object value)
        {
            if (value == null || value == DBNull.Value) return 0;
            int result;
            if (int.TryParse(Convert.ToString(value), out result)) return result;
            return 0;
        }
    }
}
