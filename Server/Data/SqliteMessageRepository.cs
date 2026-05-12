using System;
using System.Data.SQLite;

namespace Server
{
    public class SqliteMessageRepository : IMessageRepository
    {
        private readonly string _dbPath;
        private readonly string _connectionString;

        public SqliteMessageRepository(string dbPath = @"c:\Users\bbqdd\Documents\HocKy8\LTM\_FinalProject\LanChat\Data\chat_history.db")
        {
            _dbPath = dbPath;
            var dir = System.IO.Path.GetDirectoryName(_dbPath);
            if (!System.IO.Directory.Exists(dir))
            {
                System.IO.Directory.CreateDirectory(dir);
            }
            _connectionString = $"Data Source={_dbPath}";
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            try
            {
                using (var conn = new SQLiteConnection(_connectionString))
                {
                    conn.Open();
                    string sql = @"
                        CREATE TABLE IF NOT EXISTS Messages (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            RoomName TEXT NOT NULL,
                            Sender TEXT NOT NULL,
                            Message TEXT NOT NULL,
                            Timestamp DATETIME DEFAULT CURRENT_TIMESTAMP
                        );
                        CREATE TABLE IF NOT EXISTS Rooms (
                            RoomName TEXT PRIMARY KEY,
                            Password TEXT,
                            MaxUsers INTEGER,
                            OwnerName TEXT
                        );";
                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DB Init Error: {ex.Message}");
            }
        }

        public void SaveRoom(Room room)
        {
            try
            {
                using (var conn = new SQLiteConnection(_connectionString))
                {
                    conn.Open();
                    string sql = "INSERT OR REPLACE INTO Rooms (RoomName, Password, MaxUsers, OwnerName) VALUES (@name, @pass, @max, @owner)";
                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", room.Name);
                        cmd.Parameters.AddWithValue("@pass", room.Password ?? "");
                        cmd.Parameters.AddWithValue("@max", room.MaxUsers);
                        cmd.Parameters.AddWithValue("@owner", room.OwnerName ?? "");
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch { }
        }

        public void DeleteRoom(string roomName)
        {
            try
            {
                using (var conn = new SQLiteConnection(_connectionString))
                {
                    conn.Open();
                    string sql = "DELETE FROM Rooms WHERE RoomName = @name";
                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", roomName);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch { }
        }

        public System.Collections.Generic.List<Room> LoadAllRooms()
        {
            var rooms = new System.Collections.Generic.List<Room>();
            try
            {
                using (var conn = new SQLiteConnection(_connectionString))
                {
                    conn.Open();
                    string sql = "SELECT RoomName, Password, MaxUsers, OwnerName FROM Rooms";
                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                rooms.Add(new Room(
                                    reader.GetString(0),
                                    reader.GetString(1),
                                    reader.GetInt32(2),
                                    reader.GetString(3)
                                ));
                            }
                        }
                    }
                }
            }
            catch { }
            return rooms;
        }

        public void SaveMessage(string roomName, string sender, string message)
        {
            try
            {
                using (var conn = new SQLiteConnection(_connectionString))
                {
                    conn.Open();
                    string sql = "INSERT INTO Messages (RoomName, Sender, Message) VALUES (@room, @sender, @msg)";
                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@room", roomName);
                        cmd.Parameters.AddWithValue("@sender", sender);
                        cmd.Parameters.AddWithValue("@msg", message);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DB Save Error: {ex.Message}");
            }
        }

        public System.Collections.Generic.List<Shared.Packet> GetMessages(string roomName, int lastId, int limit = 50)
        {
            var msgs = new System.Collections.Generic.List<Shared.Packet>();
            try
            {
                using (var conn = new SQLiteConnection(_connectionString))
                {
                    conn.Open();
                    // Lấy các tin nhắn có ID nhỏ hơn lastId, sắp xếp giảm dần (mới nhất lấy trước)
                    string sql = "SELECT Id, Sender, Message FROM Messages WHERE RoomName = @room AND Id < @lastId ORDER BY Id DESC LIMIT @limit";
                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@room", roomName);
                        cmd.Parameters.AddWithValue("@lastId", lastId);
                        cmd.Parameters.AddWithValue("@limit", limit);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                msgs.Add(new Shared.Packet
                                {
                                    Type = Shared.PacketType.HistoryResponse,
                                    MessageId = reader.GetInt32(0),
                                    Sender = reader.GetString(1),
                                    Content = reader.GetString(2)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DB GetMessages Error: {ex.Message}");
            }
            return msgs;
        }
    }
}
