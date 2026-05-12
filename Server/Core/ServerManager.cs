using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using Shared;

namespace Server
{
    public class ServerManager
    {
        private TcpListener _listener;
        private List<ClientHandler> _globalClients = new List<ClientHandler>();
        private Dictionary<string, Room> _rooms = new Dictionary<string, Room>(StringComparer.OrdinalIgnoreCase);
        private readonly object _globalLock = new object();
        private bool _isRunning = false;
        public int Port { get; private set; }
        public IMessageRepository MessageRepo { get; }

        public ServerManager(int port, IMessageRepository repo)
        {
            Port = port;
            MessageRepo = repo;
        }

        public void Start()
        {
            // Load persistent rooms from Database
            var savedRooms = MessageRepo.LoadAllRooms();
            foreach (var r in savedRooms)
            {
                _rooms[r.Name] = r;
            }
            Console.WriteLine($"[Database] Loaded {savedRooms.Count} rooms into RAM.");

            _listener = new TcpListener(IPAddress.Any, Port);
            _listener.Start();
            _isRunning = true;
            Console.WriteLine($"Server opened on port {Port}.");

            Thread acceptThread = new Thread(AcceptLoop);
            acceptThread.IsBackground = true;
            acceptThread.Start();
        }

        public void Stop()
        {
            _isRunning = false;
            _listener.Stop();
            lock (_globalLock)
            {
                foreach (var client in _globalClients.ToList())
                {
                    client.Disconnect(true);
                }
                _globalClients.Clear();
                _rooms.Clear();
            }
        }

        private void AcceptLoop()
        {
            try
            {
                while (_isRunning)
                {
                    TcpClient client = _listener.AcceptTcpClient();
                    new ClientHandler(client, this);
                }
            }
            catch { }
        }

        public bool TryLogin(ClientHandler handler, string username)
        {
            lock (_globalLock)
            {
                if (_globalClients.Any(c => c.Username != null && c.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
                    return false;
                
                _globalClients.Add(handler);
                return true;
            }
        }

        public void RemoveGlobalClient(ClientHandler handler)
        {
            lock (_globalLock)
            {
                _globalClients.Remove(handler);
                if (handler.CurrentRoom != null)
                {
                    string roomName = handler.CurrentRoom.Name;
                    handler.CurrentRoom.RemoveClient(handler);
                    handler.CurrentRoom.Broadcast(new Packet 
                    { 
                        Type = PacketType.PublicMessage, 
                        Sender = "System", 
                        Content = $"{handler.Username} left the room." 
                    });
                }
            }
        }

        public void DeleteRoomForcefully(Room room)
        {
            lock (_globalLock)
            {
                if (room != null)
                {
                    _rooms.Remove(room.Name);
                    // Xóa khỏi DB
                    MessageRepo.DeleteRoom(room.Name);

                    room.KickAll();
                    Console.WriteLine($"Room '{room.Name}' was forcefully deleted by its owner.");
                }
            }
        }

        public bool TryCreateRoom(string roomName, string password, int maxUsers, string ownerName, out string error)
        {
            lock (_globalLock)
            {
                if (maxUsers < 2)
                {
                    error = "Room capacity must be at least 2 users!";
                    return false;
                }
                if (_rooms.ContainsKey(roomName))
                {
                    error = "Room name already exists!";
                    return false;
                }
                var newRoom = new Room(roomName, password, maxUsers, ownerName);
                _rooms[roomName] = newRoom;
                
                // Lưu vào DB để tồn tại khi tắt Server
                MessageRepo.SaveRoom(newRoom);
                
                error = "";
                return true;
            }
        }

        public Room GetRoom(string roomName)
        {
            lock (_globalLock)
            {
                _rooms.TryGetValue(roomName, out Room room);
                return room;
            }
        }

        public List<string> GetOnlineUsers()
        {
            lock (_globalLock)
            {
                return _globalClients.Where(c => c.Username != null).Select(c => c.Username).ToList();
            }
        }

        public List<string> GetActiveRooms()
        {
            lock (_globalLock)
            {
                return _rooms.Select(r => $"{r.Value.Name} ({r.Value.GetUsers().Count}/{r.Value.MaxUsers})").ToList();
            }
        }
    }
}
