using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;

namespace StrategyPattern.features.send_notification
{
    public class NotificationRepositorySQLite : INotificationRepository
    {
        private readonly string _connectionString;

        public NotificationRepositorySQLite(string dbPath = "notifications.db")
        {
            _connectionString = $"Data Source={dbPath};Version=3;";
            if (!File.Exists(dbPath))
            {
                SQLiteConnection.CreateFile(dbPath);
                using var connection = new SQLiteConnection(_connectionString);
                connection.Open();
                using var cmd = new SQLiteCommand(
                    "CREATE TABLE IF NOT EXISTS Notifications (Id INTEGER PRIMARY KEY, Channel TEXT NOT NULL, Message TEXT NOT NULL);", connection);
                cmd.ExecuteNonQuery();

                Seed();
            }
        }

        private void Seed()
        {
            using var connection = new SQLiteConnection(_connectionString);
            connection.Open();
            var notifications = new List<(string Channel, string Message)>
            {
                ("email", "Hello from Email!"),
                ("sms", "Hello from SMS!"),
                ("whatsapp", "Hello from WhatsApp!")
            };

            foreach (var n in notifications)
            {
                using var cmd = new SQLiteCommand("INSERT INTO Notifications (Channel, Message) VALUES (@Channel, @Message);", connection);
                cmd.Parameters.AddWithValue("@Channel", n.Channel);
                cmd.Parameters.AddWithValue("@Message", n.Message);
                cmd.ExecuteNonQuery();
            }
        }

        public List<Notification> GetNotifications()
        {
            var notifications = new List<Notification>();
            using var connection = new SQLiteConnection(_connectionString);
            connection.Open();
            using var cmd = new SQLiteCommand("SELECT Id, Channel, Message FROM Notifications;", connection);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                notifications.Add(new Notification(reader.GetString(2), reader.GetString(1), reader.GetInt32(0)));
            }
            return notifications;
        }
    }
}
