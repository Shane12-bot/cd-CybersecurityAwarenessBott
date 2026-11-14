
using MySqlConnector;
using System;
using System.Collections.Generic;

namespace CybersecurityAwarenessBot.GUI.Services
{
    public class ActivityLogEntry
    {
        public DateTime Timestamp { get; set; } = DateTime.Now;

        public string Activity { get; set; } = string.Empty;
    }

    public class ActivityLogService
    {
        private readonly string connectionString =
            "Server=127.0.0.1;" +
            "Port=3307;" +
            "Database=cybersecurity_bot;" +
            "User ID=cyberbot;" +
            "Password=CyberBot2026!;";

        public void LogActivity(string activity)
        {
            if (string.IsNullOrWhiteSpace(activity))
                return;

            using MySqlConnection connection =
                new MySqlConnection(connectionString);

            connection.Open();

            string query =
                "INSERT INTO activity_logs (activity) VALUES (@activity)";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@activity", activity.Trim());

            command.ExecuteNonQuery();
        }

        public List<ActivityLogEntry> GetRecentActivities(int count = 10)
        {
            List<ActivityLogEntry> activities = new();

            if (count <= 0)
                return activities;

            using MySqlConnection connection =
                new MySqlConnection(connectionString);

            connection.Open();

            string query =
                "SELECT activity, created_at FROM activity_logs " +
                "ORDER BY created_at DESC, log_id DESC LIMIT @count";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@count", count);

            using MySqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                activities.Add(new ActivityLogEntry
                {
                    Activity = reader.GetString("activity"),
                    Timestamp = reader.GetDateTime("created_at")
                });
            }

            return activities;
        }

        public int GetActivityCount()
        {
            using MySqlConnection connection =
                new MySqlConnection(connectionString);

            connection.Open();

            string query = "SELECT COUNT(*) FROM activity_logs";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            return Convert.ToInt32(command.ExecuteScalar());
        }

        public List<ActivityLogEntry> GetAllActivities()
        {
            return GetActivitiesFromDatabase(
                "SELECT activity, created_at FROM activity_logs " +
                "ORDER BY created_at DESC, log_id DESC");
        }

        public List<ActivityLogEntry> SearchActivities(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return GetAllActivities();

            List<ActivityLogEntry> activities = new();

            using MySqlConnection connection =
                new MySqlConnection(connectionString);

            connection.Open();

            string query =
                "SELECT activity, created_at FROM activity_logs " +
                "WHERE activity LIKE @keyword " +
                "ORDER BY created_at DESC, log_id DESC";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@keyword", "%" + keyword.Trim() + "%");

            using MySqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                activities.Add(new ActivityLogEntry
                {
                    Activity = reader.GetString("activity"),
                    Timestamp = reader.GetDateTime("created_at")
                });
            }

            return activities;
        }

        public void ClearActivities()
        {
            using MySqlConnection connection =
                new MySqlConnection(connectionString);

            connection.Open();

            string query = "DELETE FROM activity_logs";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.ExecuteNonQuery();
        }

        private List<ActivityLogEntry> GetActivitiesFromDatabase(
            string query)
        {
            List<ActivityLogEntry> activities = new();

            using MySqlConnection connection =
                new MySqlConnection(connectionString);

            connection.Open();

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            using MySqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                activities.Add(new ActivityLogEntry
                {
                    Activity = reader.GetString("activity"),
                    Timestamp = reader.GetDateTime("created_at")
                });
            }

            return activities;
        }
    }
}



