using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MealMate.Data;

namespace MealMate
{
    public partial class CookMenuForm : Form
    {
        private readonly int _cookId;
        private int? _selectedMenuId;

        public CookMenuForm(int cookId)
        {
            _cookId = cookId;
            InitializeComponent();
        }

        private void CookMenuForm_Load(object sender, EventArgs e)
        {
            // Keep a consistent thick dark-brown border around the date display and combo panel.
            pnlDateBorder.Paint += PnlDateBorder_Paint;
            pnlMealTimeBorder.Paint += PnlMealTimeBorder_Paint;
            dgvMenus.CellPainting += DgvMenus_CellPainting;

            txtDateDisplay.Text = dtpDate.Value.ToString("yyyy-MM-dd");
            ClearInputs();
            LoadMenus();
        }

        private void PnlDateBorder_Paint(object sender, PaintEventArgs e)
        {
            DrawPanelBorder(pnlDateBorder, e.Graphics);
        }

        private void PnlMealTimeBorder_Paint(object sender, PaintEventArgs e)
        {
            DrawPanelBorder(pnlMealTimeBorder, e.Graphics);
        }

        private void DrawPanelBorder(Panel panel, Graphics graphics)
        {
            using (Pen pen = new Pen(Color.FromArgb(59, 31, 16), 3))
            {
                Rectangle rect = new Rectangle(1, 1, panel.Width - 3, panel.Height - 3);
                graphics.DrawRectangle(pen, rect);
            }
        }

        private void DgvMenus_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            e.Paint(e.CellBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.Border);

            using (Pen pen = new Pen(Color.FromArgb(31, 107, 80), 3))
            {
                Rectangle rect = e.CellBounds;
                rect.Width -= 1;
                rect.Height -= 1;
                e.Graphics.DrawRectangle(pen, rect);
            }

            e.Handled = true;
        }

        private void txtDateDisplay_Click(object sender, EventArgs e)
        {
            ShowDatePicker();
        }

        private void btnPickDate_Click(object sender, EventArgs e)
        {
            ShowDatePicker();
        }

        private void ShowDatePicker()
        {
            try
            {
                using (MonthCalendar calendar = new MonthCalendar())
                using (Form popup = new Form())
                {
                    calendar.MaxSelectionCount = 1;
                    calendar.SetDate(dtpDate.Value);
                    calendar.BackColor = Color.FromArgb(245, 239, 230);
                    calendar.ForeColor = Color.FromArgb(59, 31, 16);
                    calendar.TitleBackColor = Color.FromArgb(111, 82, 56);
                    calendar.TitleForeColor = Color.White;
                    calendar.TrailingForeColor = Color.Gray;
                    calendar.DateSelected += (s, args) =>
                    {
                        dtpDate.Value = args.Start;
                        popup.Close();
                    };

                    popup.FormBorderStyle = FormBorderStyle.None;
                    popup.StartPosition = FormStartPosition.Manual;
                    popup.ShowInTaskbar = false;
                    popup.BackColor = Color.FromArgb(59, 31, 16); // brown border frame
                    popup.Padding = new Padding(2);
                    popup.Controls.Add(calendar);
                    popup.ClientSize = new Size(calendar.Width + 4, calendar.Height + 4);

                    Point location = pnlDateBorder.PointToScreen(new Point(0, pnlDateBorder.Height + 2));
                    Rectangle screen = Screen.FromControl(this).WorkingArea;
                    if (location.X + popup.Width > screen.Right)
                    {
                        location.X = screen.Right - popup.Width;
                    }
                    if (location.Y + popup.Height > screen.Bottom)
                    {
                        location.Y = pnlDateBorder.PointToScreen(Point.Empty).Y - popup.Height - 2;
                    }
                    popup.Location = location;

                    popup.Deactivate += (s, args) =>
                    {
                        if (!popup.IsDisposed)
                        {
                            popup.Close();
                        }
                    };

                    popup.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open the date picker.\n\n" + ex.Message,
                    "MealMate", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {
            txtDateDisplay.Text = dtpDate.Value.ToString("yyyy-MM-dd");
        }

        private void LoadMenus()
        {
            try
            {
                DataTable menusTable = new DataTable();
                menusTable.Columns.Add("Id", typeof(int));
                menusTable.Columns.Add("MenuDate", typeof(string));
                menusTable.Columns.Add("MealTime", typeof(string));
                menusTable.Columns.Add("MenuText", typeof(string));

                using (SQLiteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string sql = "SELECT Id, MenuDate, MealTime, MenuText FROM Menus ORDER BY MenuDate DESC, CASE MealTime WHEN 'Breakfast' THEN 1 WHEN 'Lunch' THEN 2 WHEN 'Dinner' THEN 3 ELSE 4 END DESC, Id DESC;";
                    using (SQLiteCommand command = new SQLiteCommand(sql, connection))
                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DataRow row = menusTable.NewRow();
                            row["Id"] = Convert.ToInt32(reader["Id"]);
                            row["MenuDate"] = reader["MenuDate"] == DBNull.Value ? string.Empty : reader["MenuDate"].ToString();
                            row["MealTime"] = reader["MealTime"] == DBNull.Value ? string.Empty : reader["MealTime"].ToString();
                            row["MenuText"] = reader["MenuText"] == DBNull.Value ? string.Empty : reader["MenuText"].ToString();
                            menusTable.Rows.Add(row);
                        }
                    }
                } // connection + command + reader disposed here before binding

                dgvMenus.Rows.Clear();
                foreach (DataRow row in menusTable.Rows)
                {
                    dgvMenus.Rows.Add(row["Id"], row["MenuDate"], row["MealTime"], row["MenuText"]);
                }

                dgvMenus.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("A database error occurred while loading menus.\n\n" + ex.Message,
                    "MealMate - Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string menuText = txtMenu.Text.Trim();
            string menuDate = dtpDate.Value.ToString("yyyy-MM-dd");
            string mealTime = cmbMealTime.SelectedItem == null ? string.Empty : cmbMealTime.SelectedItem.ToString();

            if (string.IsNullOrWhiteSpace(menuText))
            {
                MessageBox.Show("Please enter a menu.", "MealMate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMenu.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(mealTime))
            {
                MessageBox.Show("Please choose a meal time.", "MealMate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbMealTime.DroppedDown = true;
                return;
            }

            try
            {
                using (SQLiteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    using (SQLiteCommand checkCommand = new SQLiteCommand(
                        "SELECT COUNT(*) FROM Menus WHERE MenuDate = @MenuDate AND MealTime = @MealTime;", connection))
                    {
                        checkCommand.Parameters.AddWithValue("@MenuDate", menuDate);
                        checkCommand.Parameters.AddWithValue("@MealTime", mealTime);

                        long count = Convert.ToInt64(checkCommand.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show("A menu already exists for this date and meal.", "MealMate",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    using (SQLiteCommand insertCommand = new SQLiteCommand(
                        "INSERT INTO Menus (MenuDate, MealTime, MenuText, CookId) VALUES (@MenuDate, @MealTime, @MenuText, @CookId);", connection))
                    {
                        insertCommand.Parameters.AddWithValue("@MenuDate", menuDate);
                        insertCommand.Parameters.AddWithValue("@MealTime", mealTime);
                        insertCommand.Parameters.AddWithValue("@MenuText", menuText);
                        insertCommand.Parameters.AddWithValue("@CookId", _cookId);
                        insertCommand.ExecuteNonQuery();
                    }
                } // connection closed/disposed before reload

                LoadMenus();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("A database error occurred while adding the menu.\n\n" + ex.Message,
                    "MealMate - Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveEdit_Click(object sender, EventArgs e)
        {
            if (!_selectedMenuId.HasValue)
            {
                MessageBox.Show("Please select a menu row to edit.", "MealMate",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string menuText = txtMenu.Text.Trim();
            string menuDate = dtpDate.Value.ToString("yyyy-MM-dd");
            string mealTime = cmbMealTime.SelectedItem == null ? string.Empty : cmbMealTime.SelectedItem.ToString();

            if (string.IsNullOrWhiteSpace(menuText))
            {
                MessageBox.Show("Please enter a menu.", "MealMate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMenu.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(mealTime))
            {
                MessageBox.Show("Please choose a meal time.", "MealMate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbMealTime.DroppedDown = true;
                return;
            }

            try
            {
                using (SQLiteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    using (SQLiteCommand checkCommand = new SQLiteCommand(
                        "SELECT COUNT(*) FROM Menus WHERE MenuDate = @MenuDate AND MealTime = @MealTime AND Id <> @Id;", connection))
                    {
                        checkCommand.Parameters.AddWithValue("@MenuDate", menuDate);
                        checkCommand.Parameters.AddWithValue("@MealTime", mealTime);
                        checkCommand.Parameters.AddWithValue("@Id", _selectedMenuId.Value);

                        long count = Convert.ToInt64(checkCommand.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show("A menu already exists for this date and meal.", "MealMate",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    using (SQLiteCommand updateCommand = new SQLiteCommand(
                        "UPDATE Menus SET MenuDate = @MenuDate, MealTime = @MealTime, MenuText = @MenuText, CookId = @CookId WHERE Id = @Id;", connection))
                    {
                        updateCommand.Parameters.AddWithValue("@MenuDate", menuDate);
                        updateCommand.Parameters.AddWithValue("@MealTime", mealTime);
                        updateCommand.Parameters.AddWithValue("@MenuText", menuText);
                        updateCommand.Parameters.AddWithValue("@CookId", _cookId);
                        updateCommand.Parameters.AddWithValue("@Id", _selectedMenuId.Value);
                        updateCommand.ExecuteNonQuery();
                    }
                } // connection closed/disposed before reload

                LoadMenus();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("A database error occurred while saving the menu.\n\n" + ex.Message,
                    "MealMate - Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!_selectedMenuId.HasValue)
            {
                MessageBox.Show("Please select a menu row to delete.", "MealMate",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to delete the selected menu?",
                "MealMate - Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                SQLiteConnection.ClearAllPools();

                using (SQLiteConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    using (SQLiteCommand deleteCommand = new SQLiteCommand("DELETE FROM Menus WHERE Id = @Id;", connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@Id", _selectedMenuId.Value);
                        deleteCommand.ExecuteNonQuery();
                    }
                } // delete completes and connection is disposed before reload

                LoadMenus();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("A database error occurred while deleting the menu.\n\n" + ex.Message,
                    "MealMate - Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvMenus_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            try
            {
                DataGridViewRow row = dgvMenus.Rows[e.RowIndex];
                object idValue = row.Cells["colId"].Value;
                if (idValue == null || idValue == DBNull.Value)
                {
                    return;
                }

                _selectedMenuId = Convert.ToInt32(idValue);
                txtMenu.Text = row.Cells["colMenu"].Value == null ? string.Empty : row.Cells["colMenu"].Value.ToString();
                cmbMealTime.SelectedItem = row.Cells["colMeal"].Value == null ? null : row.Cells["colMeal"].Value.ToString();

                DateTime parsedDate;
                string dateText = row.Cells["colDate"].Value == null ? string.Empty : row.Cells["colDate"].Value.ToString();
                if (DateTime.TryParse(dateText, out parsedDate))
                {
                    dtpDate.Value = parsedDate;
                    txtDateDisplay.Text = parsedDate.ToString("yyyy-MM-dd");
                }
                else
                {
                    txtDateDisplay.Text = dateText;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while selecting the menu row.\n\n" + ex.Message,
                    "MealMate", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearInputs()
        {
            _selectedMenuId = null;
            txtMenu.Clear();
            dtpDate.Value = DateTime.Today;
            txtDateDisplay.Text = DateTime.Today.ToString("yyyy-MM-dd");
            cmbMealTime.SelectedIndex = -1;
            dgvMenus.ClearSelection();
        }
    }
}
