using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;
using MealMate.Data;

namespace MealMate
{
    public partial class WhoAteForm : Form
    {
        private readonly Timer _refreshTimer;
        private bool _isRefreshing;

        public WhoAteForm()
        {
            InitializeComponent();

            _refreshTimer = new Timer();
            _refreshTimer.Interval = 5000;
            _refreshTimer.Tick += RefreshTimer_Tick;
        }

        private void WhoAteForm_Load(object sender, EventArgs e)
        {
            SetupGridStyles();
            LoadWhoAteGrid();
            _refreshTimer.Start();
        }

        private void WhoAteForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            _refreshTimer.Stop();
            _refreshTimer.Tick -= RefreshTimer_Tick;
            _refreshTimer.Dispose();
        }

        private void RefreshTimer_Tick(object sender, EventArgs e)
        {
            LoadWhoAteGrid();
        }

        private void SetupGridStyles()
        {
            dgvWhoAte.BackgroundColor = Color.FromArgb(111, 82, 56);
            dgvWhoAte.DefaultCellStyle.BackColor = Color.FromArgb(111, 82, 56);
            dgvWhoAte.DefaultCellStyle.ForeColor = Color.White;
            dgvWhoAte.DefaultCellStyle.SelectionBackColor = Color.FromArgb(140, 110, 80);
            dgvWhoAte.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvWhoAte.DefaultCellStyle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            dgvWhoAte.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvWhoAte.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(232, 208, 50);
            dgvWhoAte.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(59, 31, 16);
            dgvWhoAte.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 208, 50);
            dgvWhoAte.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(59, 31, 16);
            dgvWhoAte.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            dgvWhoAte.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvWhoAte.EnableHeadersVisualStyles = false;
            dgvWhoAte.GridColor = Color.FromArgb(31, 107, 80);

            colNames.DefaultCellStyle.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            colNames.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colNames.DefaultCellStyle.BackColor = Color.FromArgb(111, 82, 56);
            colNames.DefaultCellStyle.ForeColor = Color.White;
            colNames.DefaultCellStyle.SelectionBackColor = Color.FromArgb(140, 110, 80);
            colNames.DefaultCellStyle.SelectionForeColor = Color.White;
        }

        private void LoadWhoAteGrid()
        {
            if (_isRefreshing)
            {
                return;
            }

            _isRefreshing = true;
            string today = DateTime.Today.ToString("yyyy-MM-dd");

            int selectedUserId = 0;
            string selectedColumnName = null;
            if (dgvWhoAte.CurrentCell != null && dgvWhoAte.CurrentCell.RowIndex >= 0)
            {
                DataGridViewRow selectedRow = dgvWhoAte.Rows[dgvWhoAte.CurrentCell.RowIndex];
                selectedUserId = ToInt(selectedRow.Cells[colUserId.Name].Value);
                selectedColumnName = dgvWhoAte.Columns[dgvWhoAte.CurrentCell.ColumnIndex].Name;
            }

            try
            {
                Dictionary<int, string> users = GetAllUsers();
                Dictionary<string, string> logs = GetTodaysMealLogs(today);

                dgvWhoAte.SuspendLayout();
                dgvWhoAte.Rows.Clear();

                foreach (KeyValuePair<int, string> user in users)
                {
                    int rowIndex = dgvWhoAte.Rows.Add();
                    DataGridViewRow row = dgvWhoAte.Rows[rowIndex];
                    row.Cells[colUserId.Name].Value = user.Key;
                    row.Cells[colNames.Name].Value = user.Value;
                    row.Cells[colBreakfast.Name].Value = GetCellValue(logs, user.Key, "Breakfast");
                    row.Cells[colLunch.Name].Value = GetCellValue(logs, user.Key, "Lunch");
                    row.Cells[colDinner.Name].Value = GetCellValue(logs, user.Key, "Dinner");
                    row.Height = 62;
                }

                RestoreSelection(selectedUserId, selectedColumnName);
                dgvWhoAte.ResumeLayout();
            }
            catch (SQLiteException ex)
            {
                dgvWhoAte.ResumeLayout();
                _refreshTimer.Stop();
                MessageBox.Show("A database error occurred while loading who ate today.\n\n" + ex.Message,
                    "MealMate", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _refreshTimer.Start();
            }
            catch (Exception ex)
            {
                dgvWhoAte.ResumeLayout();
                _refreshTimer.Stop();
                MessageBox.Show("Something went wrong while loading who ate today.\n\n" + ex.Message,
                    "MealMate", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _refreshTimer.Start();
            }
            finally
            {
                _isRefreshing = false;
            }
        }

        private static string GetCellValue(Dictionary<string, string> logs, int userId, string mealTime)
        {
            string key = MakeLogKey(userId, mealTime);
            string timeEaten;
            if (logs != null && logs.TryGetValue(key, out timeEaten))
            {
                return "Done " + FormatTime(timeEaten);
            }

            return "not yet";
        }

        private Dictionary<int, string> GetAllUsers()
        {
            Dictionary<int, string> users = new Dictionary<int, string>();

            try
            {
                using (SQLiteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string sql = "SELECT Id, Name FROM Users ORDER BY Name COLLATE NOCASE;";
                    using (SQLiteCommand command = new SQLiteCommand(sql, connection))
                    {
                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int id = Convert.ToInt32(reader["Id"]);
                                string name = reader["Name"] == DBNull.Value ? string.Empty : reader["Name"].ToString();
                                users[id] = name;
                            }
                        }
                    }
                }
            }
            catch (SQLiteException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("Could not read users. " + ex.Message, ex);
            }

            return users;
        }

        private Dictionary<string, string> GetTodaysMealLogs(string today)
        {
            Dictionary<string, string> logs = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            try
            {
                using (SQLiteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string sql = "SELECT UserId, MealTime, TimeEaten FROM MealLogs WHERE LogDate = @LogDate;";
                    using (SQLiteCommand command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@LogDate", today);
                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int userId = Convert.ToInt32(reader["UserId"]);
                                string mealTime = reader["MealTime"] == DBNull.Value ? string.Empty : reader["MealTime"].ToString();
                                string timeEaten = reader["TimeEaten"] == DBNull.Value ? string.Empty : reader["TimeEaten"].ToString();
                                if (!string.IsNullOrWhiteSpace(mealTime))
                                {
                                    logs[MakeLogKey(userId, mealTime)] = timeEaten;
                                }
                            }
                        }
                    }
                }
            }
            catch (SQLiteException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("Could not read today's meal logs. " + ex.Message, ex);
            }

            return logs;
        }

        private void dgvWhoAte_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            DataGridViewColumn column = dgvWhoAte.Columns[e.ColumnIndex];
            if (column == null)
            {
                return;
            }

            if (column.Name == colNames.Name)
            {
                e.CellStyle.BackColor = Color.FromArgb(111, 82, 56);
                e.CellStyle.ForeColor = Color.White;
                e.CellStyle.SelectionBackColor = Color.FromArgb(140, 110, 80);
                e.CellStyle.SelectionForeColor = Color.White;
                e.CellStyle.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                return;
            }

            if (column.Name == colBreakfast.Name || column.Name == colLunch.Name || column.Name == colDinner.Name)
            {
                string text = Convert.ToString(e.Value);
                bool done = !string.IsNullOrWhiteSpace(text) &&
                            text.StartsWith("Done", StringComparison.OrdinalIgnoreCase);

                if (done)
                {
                    e.CellStyle.BackColor = Color.FromArgb(0, 192, 96);      // #00C060
                    e.CellStyle.ForeColor = Color.White;
                    e.CellStyle.SelectionBackColor = Color.FromArgb(80, 215, 140); // lighter green, keeps text visible
                    e.CellStyle.SelectionForeColor = Color.White;
                }
                else
                {
                    e.CellStyle.BackColor = Color.FromArgb(255, 51, 51);     // #FF3333
                    e.CellStyle.ForeColor = Color.White;
                    e.CellStyle.SelectionBackColor = Color.FromArgb(255, 120, 120); // lighter red, keeps text visible
                    e.CellStyle.SelectionForeColor = Color.White;
                }

                e.CellStyle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        private void btnRemoveWrongLog_Click(object sender, EventArgs e)
        {
            if (dgvWhoAte.CurrentCell == null || dgvWhoAte.CurrentCell.RowIndex < 0)
            {
                MessageBox.Show("Please select a meal that is marked Done.", "MealMate",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dgvWhoAte.Rows[dgvWhoAte.CurrentCell.RowIndex];
            DataGridViewColumn column = dgvWhoAte.Columns[dgvWhoAte.CurrentCell.ColumnIndex];
            if (column == null)
            {
                MessageBox.Show("Please select a meal that is marked Done.", "MealMate",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string mealTime = GetMealTimeForColumn(column.Name);
            if (mealTime == null)
            {
                MessageBox.Show("Please select a meal that is marked Done.", "MealMate",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string cellText = Convert.ToString(row.Cells[column.Name].Value);
            if (string.IsNullOrWhiteSpace(cellText) || !cellText.StartsWith("Done", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Please select a meal that is marked Done.", "MealMate",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userId = ToInt(row.Cells[colUserId.Name].Value);
            string userName = Convert.ToString(row.Cells[colNames.Name].Value);
            if (userId <= 0)
            {
                MessageBox.Show("Please select a meal that is marked Done.", "MealMate",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Remove " + userName + "'s " + mealTime + " log for today?",
                "MealMate",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            string today = DateTime.Today.ToString("yyyy-MM-dd");
            try
            {
                int rowsAffected = 0;
                using (SQLiteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string sql = "DELETE FROM MealLogs WHERE UserId = @UserId AND LogDate = @LogDate AND MealTime = @MealTime;";
                    using (SQLiteCommand command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);
                        command.Parameters.AddWithValue("@LogDate", today);
                        command.Parameters.AddWithValue("@MealTime", mealTime);
                        rowsAffected = command.ExecuteNonQuery();
                    }
                }

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Log removed.", "MealMate",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("That meal log was not found. It may have already been removed.", "MealMate",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadWhoAteGrid();
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("A database error occurred while removing the meal log.\n\n" + ex.Message,
                    "MealMate", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong while removing the meal log.\n\n" + ex.Message,
                    "MealMate", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void RestoreSelection(int selectedUserId, string selectedColumnName)
        {
            if (dgvWhoAte.Rows.Count == 0)
            {
                return;
            }

            int columnIndex = 1; // Names column fallback
            if (!string.IsNullOrWhiteSpace(selectedColumnName) && dgvWhoAte.Columns.Contains(selectedColumnName))
            {
                columnIndex = dgvWhoAte.Columns[selectedColumnName].Index;
            }

            int rowIndex = 0;
            if (selectedUserId > 0)
            {
                for (int i = 0; i < dgvWhoAte.Rows.Count; i++)
                {
                    int rowUserId = ToInt(dgvWhoAte.Rows[i].Cells[colUserId.Name].Value);
                    if (rowUserId == selectedUserId)
                    {
                        rowIndex = i;
                        break;
                    }
                }
            }

            if (columnIndex < 0 || columnIndex >= dgvWhoAte.Columns.Count)
            {
                columnIndex = 1;
            }

            dgvWhoAte.CurrentCell = dgvWhoAte.Rows[rowIndex].Cells[columnIndex];
        }

        private string GetMealTimeForColumn(string columnName)
        {
            if (string.Equals(columnName, colBreakfast.Name, StringComparison.OrdinalIgnoreCase))
            {
                return "Breakfast";
            }
            if (string.Equals(columnName, colLunch.Name, StringComparison.OrdinalIgnoreCase))
            {
                return "Lunch";
            }
            if (string.Equals(columnName, colDinner.Name, StringComparison.OrdinalIgnoreCase))
            {
                return "Dinner";
            }

            return null;
        }

        private static string MakeLogKey(int userId, string mealTime)
        {
            return userId.ToString() + "|" + (mealTime ?? string.Empty).Trim().ToUpperInvariant();
        }

        private static int ToInt(object value)
        {
            if (value == null || value == DBNull.Value)
            {
                return 0;
            }

            int result;
            if (int.TryParse(Convert.ToString(value), out result))
            {
                return result;
            }

            return 0;
        }

        private static string FormatTime(string timeValue)
        {
            if (string.IsNullOrWhiteSpace(timeValue))
            {
                return timeValue;
            }

            DateTime parsed;
            if (DateTime.TryParse(timeValue, out parsed))
            {
                return parsed.ToString("h:mm tt"); // e.g. 6:30 AM
            }

            return timeValue;
        }
    }
}
