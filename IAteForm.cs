using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Windows.Forms;
using MealMate.Data;

namespace MealMate
{
    public partial class IAteForm : Form
    {
        private readonly int _userId;
        private readonly Timer _refreshTimer;
        private readonly ToolTip _toolTip;
        private readonly Dictionary<string, MealRow> _rows = new Dictionary<string, MealRow>(StringComparer.OrdinalIgnoreCase);
        private bool _isRefreshing;

        private class MealRow
        {
            public string MealTime;
            public CheckBox CheckBox;
            public bool HasMenu;
            public bool IsLogged;
            public string MenuText;
        }

        public IAteForm(int userId)
        {
            _userId = userId;
            InitializeComponent();

            _toolTip = new ToolTip();
            _refreshTimer = new Timer();
            _refreshTimer.Interval = 5000;
            _refreshTimer.Tick += RefreshTimer_Tick;

            this.Load += IAteForm_Load;
            this.FormClosed += IAteForm_FormClosed;

            btnRecord.Click += btnRecord_Click;
            btnMenu.Click += btnMenu_Click;
            btnExit.Click += btnExit_Click;
        }

        private void IAteForm_Load(object sender, EventArgs e)
        {
            _rows.Clear();
            _rows["Breakfast"] = new MealRow { MealTime = "Breakfast", CheckBox = chkBreakfast };
            _rows["Lunch"] = new MealRow { MealTime = "Lunch", CheckBox = chkLunch };
            _rows["Dinner"] = new MealRow { MealTime = "Dinner", CheckBox = chkDinner };

            foreach (KeyValuePair<string, MealRow> pair in _rows)
            {
                MealRow row = pair.Value;
                row.CheckBox.AutoCheck = true;
                row.CheckBox.Checked = false;
                row.CheckBox.Visible = false;
                row.CheckBox.Text = row.MealTime;
                row.CheckBox.Click += MealCheckBox_Click;
            }

            RefreshMealStatus();
            _refreshTimer.Start();
        }

        private void IAteForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            _refreshTimer.Stop();
            _refreshTimer.Tick -= RefreshTimer_Tick;
            _refreshTimer.Dispose();
            _toolTip.Dispose();
        }

        private void RefreshTimer_Tick(object sender, EventArgs e)
        {
            RefreshMealStatus();
        }

        private void MealCheckBox_Click(object sender, EventArgs e)
        {
            CheckBox checkBox = sender as CheckBox;
            if (checkBox == null)
            {
                return;
            }

            MealRow row = FindRowByCheckBox(checkBox);
            if (row == null)
            {
                return;
            }

            // Locked (already logged) meals must stay ticked and cannot be changed.
            if (row.IsLogged)
            {
                checkBox.Checked = true;
                checkBox.AutoCheck = false;
                return;
            }

            // Visible, not-logged meals can be ticked/unticked (even if no menu is posted); nothing is saved yet.
            row.CheckBox.AutoCheck = true;
        }

        private MealRow FindRowByCheckBox(CheckBox checkBox)
        {
            foreach (KeyValuePair<string, MealRow> pair in _rows)
            {
                if (object.ReferenceEquals(pair.Value.CheckBox, checkBox))
                {
                    return pair.Value;
                }
            }

            return null;
        }

        private void RefreshMealStatus()
        {
            if (_isRefreshing || _rows.Count == 0)
            {
                return;
            }

            _isRefreshing = true;
            string today = DateTime.Today.ToString("yyyy-MM-dd");

            try
            {
                // Keep any pending ticks the member has made (including meals with no posted menu).
                Dictionary<string, bool> pendingSelections = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
                foreach (KeyValuePair<string, MealRow> pair in _rows)
                {
                    MealRow row = pair.Value;
                    pendingSelections[row.MealTime] = !row.IsLogged && row.CheckBox.Checked;
                }

                Dictionary<string, string> menus = GetTodaysMenus(today);
                Dictionary<string, string> logs = GetTodaysLogs(today);

                foreach (KeyValuePair<string, MealRow> pair in _rows)
                {
                    MealRow row = pair.Value;
                    string menuText;
                    string timeEaten;
                    bool hasMenu = menus.TryGetValue(row.MealTime, out menuText) && !string.IsNullOrWhiteSpace(menuText);

                    row.HasMenu = hasMenu;
                    row.MenuText = hasMenu ? menuText : null;
                    row.IsLogged = false;

                    // Always visible and clickable, whether or not a menu was posted.
                    row.CheckBox.Visible = true;

                    // Menu text only changes the label.
                    row.CheckBox.Text = hasMenu ? (row.MealTime + " - " + menuText) : row.MealTime;

                    if (logs.TryGetValue(row.MealTime, out timeEaten))
                    {
                        // Already eaten today: ticked and locked (do not use Enabled = false).
                        row.IsLogged = true;
                        row.CheckBox.Checked = true;
                        row.CheckBox.AutoCheck = false;
                        _toolTip.SetToolTip(row.CheckBox, "Already logged at " + FormatTime(timeEaten));
                    }
                    else
                    {
                        row.IsLogged = false;
                        row.CheckBox.AutoCheck = true;
                        row.CheckBox.Checked = pendingSelections.ContainsKey(row.MealTime) && pendingSelections[row.MealTime];
                        _toolTip.SetToolTip(row.CheckBox, string.Empty);
                    }
                }
            }
            catch (SQLiteException ex)
            {
                _refreshTimer.Stop();
                MessageBox.Show("A database error occurred while loading today's meals.\n\n" + ex.Message,
                    "MealMate", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _refreshTimer.Start();
            }
            catch (Exception ex)
            {
                _refreshTimer.Stop();
                MessageBox.Show("Something went wrong while loading today's meals.\n\n" + ex.Message,
                    "MealMate", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _refreshTimer.Start();
            }
            finally
            {
                _isRefreshing = false;
            }
        }

        private Dictionary<string, string> GetTodaysMenus(string today)
        {
            Dictionary<string, string> menus = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            try
            {
                using (SQLiteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string sql = "SELECT MealTime, MenuText FROM Menus WHERE MenuDate = @MenuDate;";
                    using (SQLiteCommand command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@MenuDate", today);
                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string mealTime = reader["MealTime"] == DBNull.Value ? string.Empty : reader["MealTime"].ToString();
                                string menuText = reader["MenuText"] == DBNull.Value ? string.Empty : reader["MenuText"].ToString();
                                if (!string.IsNullOrWhiteSpace(mealTime))
                                {
                                    menus[mealTime] = menuText;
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
                throw new Exception("Could not read today's menus. " + ex.Message, ex);
            }

            return menus;
        }

        private Dictionary<string, string> GetTodaysLogs(string today)
        {
            Dictionary<string, string> logs = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            try
            {
                using (SQLiteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string sql = "SELECT MealTime, TimeEaten FROM MealLogs WHERE UserId = @UserId AND LogDate = @LogDate;";
                    using (SQLiteCommand command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", _userId);
                        command.Parameters.AddWithValue("@LogDate", today);
                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string mealTime = reader["MealTime"] == DBNull.Value ? string.Empty : reader["MealTime"].ToString();
                                string timeEaten = reader["TimeEaten"] == DBNull.Value ? string.Empty : reader["TimeEaten"].ToString();
                                if (!string.IsNullOrWhiteSpace(mealTime))
                                {
                                    logs[mealTime] = timeEaten;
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

        private void btnRecord_Click(object sender, EventArgs e)
        {
            List<string> pendingMeals = new List<string>();
            foreach (KeyValuePair<string, MealRow> pair in _rows)
            {
                MealRow row = pair.Value;
                // Save every newly ticked meal, even if no menu was posted.
                if (row.CheckBox.Visible && !row.IsLogged && row.CheckBox.Checked)
                {
                    pendingMeals.Add(row.MealTime);
                }
            }

            if (pendingMeals.Count == 0)
            {
                MessageBox.Show("Please tick at least one meal.", "MealMate",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string today = DateTime.Today.ToString("yyyy-MM-dd");
            string nowTime = DateTime.Now.ToString("hh:mm tt");

            try
            {
                int savedCount = 0;
                bool alreadyLoggedFound = false;

                using (SQLiteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    foreach (string mealTime in pendingMeals)
                    {
                        // Check first so the same meal is never saved twice.
                        using (SQLiteCommand checkCommand = new SQLiteCommand(
                            "SELECT COUNT(*) FROM MealLogs WHERE UserId = @UserId AND LogDate = @LogDate AND MealTime = @MealTime;", connection))
                        {
                            checkCommand.Parameters.AddWithValue("@UserId", _userId);
                            checkCommand.Parameters.AddWithValue("@LogDate", today);
                            checkCommand.Parameters.AddWithValue("@MealTime", mealTime);
                            long exists = Convert.ToInt64(checkCommand.ExecuteScalar());
                            if (exists > 0)
                            {
                                alreadyLoggedFound = true;
                                continue;
                            }
                        }

                        using (SQLiteCommand insertCommand = new SQLiteCommand(
                            "INSERT INTO MealLogs (UserId, LogDate, MealTime, TimeEaten) VALUES (@UserId, @LogDate, @MealTime, @TimeEaten);", connection))
                        {
                            insertCommand.Parameters.AddWithValue("@UserId", _userId);
                            insertCommand.Parameters.AddWithValue("@LogDate", today);
                            insertCommand.Parameters.AddWithValue("@MealTime", mealTime);
                            insertCommand.Parameters.AddWithValue("@TimeEaten", nowTime);
                            insertCommand.ExecuteNonQuery();
                            savedCount++;
                        }
                    }
                }

                if (savedCount > 0)
                {
                    MessageBox.Show("Meal recorded. Enjoy!", "MealMate",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (alreadyLoggedFound)
                {
                    MessageBox.Show("Already logged.", "MealMate",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Please tick at least one meal.", "MealMate",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                RefreshMealStatus();
            }
            catch (SQLiteException ex)
            {
                string message = ex.Message ?? string.Empty;
                if (message.IndexOf("UNIQUE", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    message.IndexOf("constraint", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    MessageBox.Show("Already logged.", "MealMate",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshMealStatus();
                    return;
                }

                MessageBox.Show("A database error occurred while saving your meal record.\n\n" + ex.Message,
                    "MealMate", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong while saving your meal record.\n\n" + ex.Message,
                    "MealMate", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            string today = DateTime.Today.ToString("yyyy-MM-dd");

            try
            {
                Dictionary<string, string> menus = GetTodaysMenus(today);
                string message =
                    "Breakfast: " + GetMenuTextOrNotPosted(menus, "Breakfast") + Environment.NewLine +
                    "Lunch: " + GetMenuTextOrNotPosted(menus, "Lunch") + Environment.NewLine +
                    "Dinner: " + GetMenuTextOrNotPosted(menus, "Dinner") + Environment.NewLine +
                    Environment.NewLine +
                    "Date: " + DateTime.Today.ToString("MMMM dd, yyyy");

                MessageBox.Show(message, "Today's Menu", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("A database error occurred while loading today's menu.\n\n" + ex.Message,
                    "MealMate", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong while loading today's menu.\n\n" + ex.Message,
                    "MealMate", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string GetMenuTextOrNotPosted(Dictionary<string, string> menus, string mealTime)
        {
            string menuText;
            if (menus != null && menus.TryGetValue(mealTime, out menuText) && !string.IsNullOrWhiteSpace(menuText))
            {
                return menuText;
            }

            return "Not posted yet";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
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
                return parsed.ToString("hh:mm tt");
            }

            return timeValue;
        }
    }
}
