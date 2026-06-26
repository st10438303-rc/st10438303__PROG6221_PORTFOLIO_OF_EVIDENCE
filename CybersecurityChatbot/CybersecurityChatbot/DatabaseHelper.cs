// Database/DatabaseHelper.cs
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace CybersecurityChatbotWPF.Database
{
    public class DatabaseHelper
    {
        private string connectionString;
        private string lastError;

        public DatabaseHelper()
        {
            // Configuração padrão - ATUALIZE COM SUAS CREDENCIAIS
            string server = "localhost";
            string database = "cyberchatbot";
            string username = "root";
            string password = "sua_senha_aqui"; // <-- ATUALIZE AQUI!

            connectionString = $"Server={server};Database={database};Uid={username};Pwd={password};";

            // Tenta inicializar o banco de dados
            try
            {
                InitializeDatabase();
            }
            catch (Exception ex)
            {
                lastError = ex.Message;
                System.Diagnostics.Debug.WriteLine($"Database initialization error: {ex.Message}");
            }
        }

        // Construtor alternativo com parâmetros
        public DatabaseHelper(string server, string database, string username, string password)
        {
            connectionString = $"Server={server};Database={database};Uid={username};Pwd={password};";

            try
            {
                InitializeDatabase();
            }
            catch (Exception ex)
            {
                lastError = ex.Message;
                System.Diagnostics.Debug.WriteLine($"Database initialization error: {ex.Message}");
            }
        }

        public string GetLastError() => lastError;

        public bool TestConnection()
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                lastError = ex.Message;
                return false;
            }
        }

        private void InitializeDatabase()
        {
            // Primeiro, tenta criar o banco de dados se não existir
            CreateDatabaseIfNotExists();

            // Depois, cria a tabela
            CreateTasksTable();
        }

        private void CreateDatabaseIfNotExists()
        {
            // String de conexão sem o banco de dados específico
            string masterConnectionString = connectionString.Replace("Database=cyberchatbot;", "");

            try
            {
                using (var connection = new MySqlConnection(masterConnectionString))
                {
                    connection.Open();

                    string query = "CREATE DATABASE IF NOT EXISTS cyberchatbot";
                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to create database: {ex.Message}");
            }
        }

        private void CreateTasksTable()
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                string query = @"
                    CREATE TABLE IF NOT EXISTS tasks (
                        id INT AUTO_INCREMENT PRIMARY KEY,
                        title VARCHAR(255) NOT NULL,
                        description TEXT,
                        reminder_date DATETIME,
                        is_completed BOOLEAN DEFAULT FALSE,
                        created_at DATETIME DEFAULT CURRENT_TIMESTAMP
                    )";

                using (var cmd = new MySqlCommand(query, connection))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public int AddTask(string title, string description, DateTime? reminderDate = null)
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"
                        INSERT INTO tasks (title, description, reminder_date) 
                        VALUES (@title, @description, @reminderDate);
                        SELECT LAST_INSERT_ID();";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@title", title);
                        cmd.Parameters.AddWithValue("@description", description);

                        if (reminderDate.HasValue)
                            cmd.Parameters.AddWithValue("@reminderDate", reminderDate.Value);
                        else
                            cmd.Parameters.AddWithValue("@reminderDate", DBNull.Value);

                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                lastError = ex.Message;
                throw new Exception($"Failed to add task: {ex.Message}");
            }
        }

        public List<CyberTask> GetTasks(bool includeCompleted = false)
        {
            var tasks = new List<CyberTask>();

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    string query = includeCompleted ?
                        "SELECT * FROM tasks ORDER BY created_at DESC" :
                        "SELECT * FROM tasks WHERE is_completed = FALSE ORDER BY created_at DESC";

                    using (var cmd = new MySqlCommand(query, connection))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            tasks.Add(new CyberTask
                            {
                                Id = reader.GetInt32("id"),
                                Title = reader.GetString("title"),
                                Description = reader.GetString("description"),
                                ReminderDate = reader.IsDBNull(reader.GetOrdinal("reminder_date")) ?
                                    null : reader.GetDateTime("reminder_date"),
                                IsCompleted = reader.GetBoolean("is_completed"),
                                CreatedAt = reader.GetDateTime("created_at")
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lastError = ex.Message;
                throw new Exception($"Failed to get tasks: {ex.Message}");
            }

            return tasks;
        }

        public void DeleteTask(int taskId)
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "DELETE FROM tasks WHERE id = @id";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", taskId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                lastError = ex.Message;
                throw new Exception($"Failed to delete task: {ex.Message}");
            }
        }

        public void MarkTaskCompleted(int taskId)
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "UPDATE tasks SET is_completed = TRUE WHERE id = @id";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", taskId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                lastError = ex.Message;
                throw new Exception($"Failed to mark task completed: {ex.Message}");
            }
        }

        public string GetDatabaseInfo()
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    return $"Connected to: {connection.Database} on {connection.DataSource}";
                }
            }
            catch (Exception ex)
            {
                return $"Connection failed: {ex.Message}";
            }
        }
    }

    public class CyberTask
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime? ReminderDate { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }

        public string DisplayText => $"[{(IsCompleted ? "✓" : " ")}] {Title} - {Description}" +
                                     (ReminderDate.HasValue ? $" (Reminder: {ReminderDate.Value.ToShortDateString()})" : "");
    }
}