using System;
using System.Data.SQLite;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace MealMate.Data
{
    public static class DatabaseHelper
    {
        private static readonly string DatabaseFileName = "mealmate.db";
        private static readonly string DatabasePath = Path.Combine(Application.StartupPath, DatabaseFileName);
        private static readonly string ConnectionString = "Data Source=" + DatabasePath + ";Version=3;Pooling=False;Journal Mode=WAL;Default Timeout=30;";

        public static string DbPath
        {
            get { return DatabasePath; }
        }

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(ConnectionString);
        }

        public static void InitializeDatabase()
        {
            try
            {
                bool isNewDatabase = !File.Exists(DatabasePath);

                if (isNewDatabase)
                {
                    SQLiteConnection.CreateFile(DatabasePath);
                }

                using (SQLiteConnection connection = GetConnection())
                {
                    connection.Open();

                    using (SQLiteCommand pragmaCommand = new SQLiteCommand("PRAGMA foreign_keys = ON;", connection))
                    {
                        pragmaCommand.ExecuteNonQuery();
                    }

                    using (SQLiteCommand journalCommand = new SQLiteCommand("PRAGMA journal_mode=WAL;", connection))
                    {
                        journalCommand.ExecuteNonQuery();
                    }

                    using (SQLiteCommand busyTimeoutCommand = new SQLiteCommand("PRAGMA busy_timeout=30000;", connection))
                    {
                        busyTimeoutCommand.ExecuteNonQuery();
                    }

                    CreateTables(connection);

                    if (isNewDatabase)
                    {
                        SeedSampleData(connection);
                    }
                    else
                    {
                        SeedSampleDataIfEmpty(connection);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to initialize the MealMate database. " + ex.Message, ex);
            }
        }

        private static void CreateTables(SQLiteConnection connection)
        {
            try
            {
                string createUsersTable = @"
                    CREATE TABLE IF NOT EXISTS Users (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL UNIQUE,
                        PasswordHash TEXT NOT NULL,
                        Role TEXT NOT NULL CHECK (Role IN ('Member', 'Cook'))
                    );";

                string createMenusTable = @"
                    CREATE TABLE IF NOT EXISTS Menus (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        MenuDate TEXT NOT NULL,
                        MealTime TEXT NOT NULL,
                        MenuText TEXT NOT NULL,
                        CookId INTEGER NOT NULL,
                        FOREIGN KEY (CookId) REFERENCES Users(Id) ON DELETE CASCADE
                    );";

                string createMealLogsTable = @"
                    CREATE TABLE IF NOT EXISTS MealLogs (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        UserId INTEGER NOT NULL,
                        LogDate TEXT NOT NULL,
                        MealTime TEXT NOT NULL,
                        TimeEaten TEXT,
                        FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
                        UNIQUE (UserId, LogDate, MealTime)
                    );";

                ExecuteNonQuery(connection, createUsersTable);
                ExecuteNonQuery(connection, createMenusTable);
                ExecuteNonQuery(connection, createMealLogsTable);
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to create database tables. " + ex.Message, ex);
            }
        }

        private static void SeedSampleDataIfEmpty(SQLiteConnection connection)
        {
            try
            {
                using (SQLiteCommand command = new SQLiteCommand("SELECT COUNT(*) FROM Users;", connection))
                {
                    long count = Convert.ToInt64(command.ExecuteScalar());
                    if (count == 0)
                    {
                        SeedSampleData(connection);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to check existing database data. " + ex.Message, ex);
            }
        }

        private static void SeedSampleData(SQLiteConnection connection)
        {
            using (SQLiteTransaction transaction = connection.BeginTransaction())
            {
                try
                {
                    long cookId = InsertUser(connection, transaction, "nanay_cook", HashPassword("cook123"), "Cook");
                    InsertUser(connection, transaction, "juan_member", HashPassword("member123"), "Member");

                    string today = DateTime.Now.ToString("yyyy-MM-dd");
                    InsertMenu(connection, transaction, today, "Breakfast", "Sinangag, Itlog, at Kape", cookId);
                    InsertMenu(connection, transaction, today, "Lunch", "Chicken Adobo with Rice", cookId);
                    InsertMenu(connection, transaction, today, "Dinner", "Sinigang na Baboy with Rice", cookId);

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    try
                    {
                        transaction.Rollback();
                    }
                    catch
                    {
                        // Ignore rollback errors; the original error is more important.
                    }

                    throw new Exception("Failed to seed sample data. " + ex.Message, ex);
                }
            }
        }

        private static long InsertUser(SQLiteConnection connection, SQLiteTransaction transaction, string name, string passwordHash, string role)
        {
            try
            {
                string sql = @"
                    INSERT INTO Users (Name, PasswordHash, Role)
                    VALUES (@Name, @PasswordHash, @Role);
                    SELECT last_insert_rowid();";

                using (SQLiteCommand command = new SQLiteCommand(sql, connection, transaction))
                {
                    command.Parameters.AddWithValue("@Name", name);
                    command.Parameters.AddWithValue("@PasswordHash", passwordHash);
                    command.Parameters.AddWithValue("@Role", role);
                    return Convert.ToInt64(command.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to insert sample user '" + name + "'. " + ex.Message, ex);
            }
        }

        private static void InsertMenu(SQLiteConnection connection, SQLiteTransaction transaction, string menuDate, string mealTime, string menuText, long cookId)
        {
            try
            {
                string sql = @"
                    INSERT INTO Menus (MenuDate, MealTime, MenuText, CookId)
                    VALUES (@MenuDate, @MealTime, @MenuText, @CookId);";

                using (SQLiteCommand command = new SQLiteCommand(sql, connection, transaction))
                {
                    command.Parameters.AddWithValue("@MenuDate", menuDate);
                    command.Parameters.AddWithValue("@MealTime", mealTime);
                    command.Parameters.AddWithValue("@MenuText", menuText);
                    command.Parameters.AddWithValue("@CookId", cookId);
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to insert sample menu. " + ex.Message, ex);
            }
        }

        public static string HashPassword(string password)
        {
            if (password == null)
            {
                password = string.Empty;
            }

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha256.ComputeHash(bytes);
                StringBuilder builder = new StringBuilder(hash.Length * 2);

                for (int i = 0; i < hash.Length; i++)
                {
                    builder.Append(hash[i].ToString("x2"));
                }

                return builder.ToString();
            }
        }

        public static void ShowDatabaseError(string action, Exception ex)
        {
            string message = "A database error occurred";

            if (!string.IsNullOrWhiteSpace(action))
            {
                message += " while " + action;
            }

            message += ".\n\n" + ex.Message;

            MessageBox.Show(message, "MealMate - Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private static void ExecuteNonQuery(SQLiteConnection connection, string sql)
        {
            try
            {
                using (SQLiteCommand command = new SQLiteCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to execute database command. " + ex.Message, ex);
            }
        }
    }
}
