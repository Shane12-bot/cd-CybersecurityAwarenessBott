
using System;
using System.Collections.Generic;
using MySqlConnector;

namespace CybersecurityAwarenessBot.GUI.Services
{
    public class CybersecurityTask
    {
        public int TaskId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime? ReminderDate { get; set; }

        public bool IsCompleted { get; set; }
    }

    public class TaskService
    {
        private readonly string connectionString =
            "Server=127.0.0.1;" +
            "Port=3307;" +
            "Database=cybersecurity_bot;" +
            "User ID=cyberbot;" +
            "Password=CyberBot2026!;";

        public void AddTask(CybersecurityTask task)
        {
            if (task == null)
                throw new ArgumentNullException(nameof(task));

            if (string.IsNullOrWhiteSpace(task.Title))
                throw new ArgumentException("A task title is required.");

            using MySqlConnection connection =
                new MySqlConnection(connectionString);

            connection.Open();

            string query = @"
                INSERT INTO tasks
                (title, description, reminder_date, is_completed)
                VALUES
                (@title, @description, @reminder, @completed)";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@title", task.Title.Trim());

            command.Parameters.AddWithValue(
                "@description",
                string.IsNullOrWhiteSpace(task.Description)
                    ? DBNull.Value
                    : task.Description.Trim());

            command.Parameters.AddWithValue(
                "@reminder",
                task.ReminderDate.HasValue
                    ? (object)task.ReminderDate.Value
                    : DBNull.Value);

            command.Parameters.AddWithValue(
                "@completed", task.IsCompleted);

            command.ExecuteNonQuery();
        }

        public List<CybersecurityTask> GetAllTasks()
        {
            List<CybersecurityTask> tasks = new();

            using MySqlConnection connection =
                new MySqlConnection(connectionString);

            connection.Open();

            string query = @"
                SELECT task_id, title, description,
                       reminder_date, is_completed
                FROM tasks
                ORDER BY task_id DESC";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            using MySqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                tasks.Add(ReadTask(reader));
            }

            return tasks;
        }

        public List<CybersecurityTask> GetDueReminders()
        {
            List<CybersecurityTask> dueTasks = new();

            using MySqlConnection connection =
                new MySqlConnection(connectionString);

            connection.Open();

            string query = @"
                SELECT task_id, title, description,
                       reminder_date, is_completed
                FROM tasks
                WHERE reminder_date IS NOT NULL
                  AND reminder_date <= @currentTime
                  AND is_completed = FALSE
                ORDER BY reminder_date ASC";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@currentTime", DateTime.Now);

            using MySqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                dueTasks.Add(ReadTask(reader));
            }

            return dueTasks;
        }

        public void MarkTaskCompleted(int taskId)
        {
            UpdateTaskStatus(taskId, true);
        }

        public void DeleteTask(int taskId)
        {
            if (taskId <= 0)
                throw new ArgumentException("Invalid task ID.");

            using MySqlConnection connection =
                new MySqlConnection(connectionString);

            connection.Open();

            string query =
                "DELETE FROM tasks WHERE task_id = @id";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@id", taskId);

            command.ExecuteNonQuery();
        }

        private void UpdateTaskStatus(int taskId, bool completed)
        {
            if (taskId <= 0)
                throw new ArgumentException("Invalid task ID.");

            using MySqlConnection connection =
                new MySqlConnection(connectionString);

            connection.Open();

            string query = @"
                UPDATE tasks
                SET is_completed = @completed
                WHERE task_id = @id";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@completed", completed);

            command.Parameters.AddWithValue("@id", taskId);

            command.ExecuteNonQuery();
        }

        private CybersecurityTask ReadTask(MySqlDataReader reader)
        {
            int descriptionIndex =
                reader.GetOrdinal("description");

            int reminderIndex =
                reader.GetOrdinal("reminder_date");

            return new CybersecurityTask
            {
                TaskId = reader.GetInt32("task_id"),

                Title = reader.GetString("title"),

                Description = reader.IsDBNull(descriptionIndex)
                    ? string.Empty
                    : reader.GetString("description"),

                ReminderDate = reader.IsDBNull(reminderIndex)
                    ? (DateTime?)null
                    : reader.GetDateTime("reminder_date"),

                IsCompleted = reader.GetBoolean("is_completed")
            };
        }
    }
}
