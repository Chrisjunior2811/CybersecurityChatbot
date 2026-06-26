using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace CybersecurityChatbotGUI
{
    /// <summary>
    /// Task 1 — Database Integration.
    /// Handles all MySQL operations for storing and retrieving cybersecurity tasks.
    /// Connection string targets a local MySQL instance — update as needed.
    /// </summary>
    public class DatabaseService
    {
        // ── Update these values to match your MySQL setup ──────────
        private const string Host = "localhost";
        private const string Port = "3306";
        private const string Database = "cybersecurity_bot";
        private const string User = "root";
        private const string Password = "";   // ← set your MySQL password here

        private readonly string _connectionString;

        public DatabaseService()
        {
            _connectionString =
                $"Server={Host};Port={Port};Database={Database};" +
                $"Uid={User};Pwd={Password};SslMode=None;";
        }

        // ─── Initialise ───────────────────────────────────────────────────────────

        /// <summary>
        /// Creates the database and tasks table if they do not exist.
        /// Called once on application startup.
        /// </summary>
        public void Initialise()
        {
            try
            {
                // First connect without specifying the database to create it
                string initConn =
                    $"Server={Host};Port={Port};Uid={User};Pwd={Password};SslMode=None;";

                using var conn = new MySqlConnection(initConn);
                conn.Open();

                string createDb = $"CREATE DATABASE IF NOT EXISTS `{Database}`;";
                new MySqlCommand(createDb, conn).ExecuteNonQuery();
                conn.Close();

                // Now connect to the database and create the table
                using var conn2 = new MySqlConnection(_connectionString);
                conn2.Open();

                string createTable = @"
                    CREATE TABLE IF NOT EXISTS tasks (
                        id            INT AUTO_INCREMENT PRIMARY KEY,
                        title         VARCHAR(200)  NOT NULL,
                        description   TEXT,
                        status        VARCHAR(50)   DEFAULT 'Pending',
                        reminder_date DATE          NULL,
                        created_at    DATETIME      DEFAULT CURRENT_TIMESTAMP
                    );";
                new MySqlCommand(createTable, conn2).ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                // MySQL not available — app continues without DB (graceful degradation)
                System.Diagnostics.Debug.WriteLine($"DB init failed: {ex.Message}");
            }
        }

        // ─── CRUD Operations ──────────────────────────────────────────────────────

        /// <summary>Adds a new task to the database.</summary>
        public bool AddTask(CyberTask task)
        {
            try
            {
                using var conn = new MySqlConnection(_connectionString);
                conn.Open();

                string sql = @"INSERT INTO tasks (title, description, status, reminder_date)
                               VALUES (@title, @desc, @status, @reminder)";
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@title", task.Title);
                cmd.Parameters.AddWithValue("@desc", task.Description);
                cmd.Parameters.AddWithValue("@status", task.Status);
                cmd.Parameters.AddWithValue("@reminder",
                    task.ReminderDate.HasValue ? (object)task.ReminderDate.Value : DBNull.Value);

                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AddTask failed: {ex.Message}");
                return false;
            }
        }

        /// <summary>Returns all tasks from the database.</summary>
        public List<CyberTask> GetAllTasks()
        {
            var tasks = new List<CyberTask>();
            try
            {
                using var conn = new MySqlConnection(_connectionString);
                conn.Open();

                string sql = "SELECT id, title, description, status, reminder_date FROM tasks ORDER BY id DESC";
                using var cmd = new MySqlCommand(sql, conn);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    tasks.Add(new CyberTask
                    {
                        Id = reader.GetInt32("id"),
                        Title = reader.GetString("title"),
                        Description = reader.IsDBNull(reader.GetOrdinal("description"))
                                        ? "" : reader.GetString("description"),
                        Status = reader.GetString("status"),
                        ReminderDate = reader.IsDBNull(reader.GetOrdinal("reminder_date"))
                                        ? null : reader.GetDateTime("reminder_date")
                    });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetAllTasks failed: {ex.Message}");
            }
            return tasks;
        }

        /// <summary>Marks a task as completed in the database.</summary>
        public bool MarkComplete(int taskId)
        {
            try
            {
                using var conn = new MySqlConnection(_connectionString);
                conn.Open();
                string sql = "UPDATE tasks SET status = 'Completed' WHERE id = @id";
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", taskId);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"MarkComplete failed: {ex.Message}");
                return false;
            }
        }

        /// <summary>Deletes a task from the database.</summary>
        public bool DeleteTask(int taskId)
        {
            try
            {
                using var conn = new MySqlConnection(_connectionString);
                conn.Open();
                string sql = "DELETE FROM tasks WHERE id = @id";
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", taskId);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DeleteTask failed: {ex.Message}");
                return false;
            }
        }

        /// <summary>Returns true if MySQL is reachable.</summary>
        public bool IsAvailable()
        {
            try
            {
                using var conn = new MySqlConnection(_connectionString);
                conn.Open();
                return true;
            }
            catch { return false; }
        }
    }
}