
using MySqlConnector;
using System;
using System.Collections.Generic;

namespace CybersecurityAwarenessBot.GUI.Services
{
    public class ConversationEntry
    {
        public int ConversationId { get; set; }

        public string Sender { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public DateTime Timestamp { get; set; }
    }

    public class ConversationHistoryService
    {
        private readonly string connectionString =
            "Server=127.0.0.1;" +
            "Port=3307;" +
            "Database=cybersecurity_bot;" +
            "User ID=cyberbot;" +
            "Password=CyberBot2026!;";

        public void SaveMessage(string sender, string message)
        {
            if (string.IsNullOrWhiteSpace(sender) ||
                string.IsNullOrWhiteSpace(message))
                return;

            using MySqlConnection connection =
                new MySqlConnection(connectionString);

            connection.Open();

            string query =
                "INSERT INTO conversation_history (sender, message) " +
                "VALUES (@sender, @message)";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@sender", sender.Trim());
            command.Parameters.AddWithValue("@message", message.Trim());

            command.ExecuteNonQuery();
        }

        public List<ConversationEntry> GetConversationHistory(int count = 50)
        {
            List<ConversationEntry> history = new();

            if (count <= 0)
                return history;

            using MySqlConnection connection =
                new MySqlConnection(connectionString);

            connection.Open();

            string query =
                "SELECT conversation_id, sender, message, created_at " +
                "FROM conversation_history " +
                "ORDER BY created_at DESC, conversation_id DESC " +
                "LIMIT @count";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@count", count);

            using MySqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                history.Add(new ConversationEntry
                {
                    ConversationId = reader.GetInt32("conversation_id"),
                    Sender = reader.GetString("sender"),
                    Message = reader.GetString("message"),
                    Timestamp = reader.GetDateTime("created_at")
                });
            }

            history.Reverse();

            return history;
        }

        public void ClearConversationHistory()
        {
            using MySqlConnection connection =
                new MySqlConnection(connectionString);

            connection.Open();

            string query = "DELETE FROM conversation_history";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.ExecuteNonQuery();
        }
    }
}

