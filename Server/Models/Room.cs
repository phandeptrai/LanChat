using System.Collections.Generic;
using Shared;

namespace Server
{
    public class Room
    {
        public string Name { get; set; }
        public string Password { get; set; }
        public int MaxUsers { get; set; }
        public string OwnerName { get; private set; }
        
        private List<ClientHandler> _clients = new List<ClientHandler>();
        private readonly object _lock = new object();

        public Room(string name, string password, int maxUsers, string ownerName)
        {
            Name = name;
            Password = password;
            MaxUsers = maxUsers;
            OwnerName = ownerName;
        }

        public void KickAll()
        {
            lock (_lock)
            {
                foreach (var c in _clients) c.CurrentRoom = null;
                _clients.Clear();
            }
        }

        public bool TryAddClient(ClientHandler client, string password, out string errorMsg)
        {
            lock (_lock)
            {
                if (!string.IsNullOrEmpty(Password) && Password != password)
                {
                    errorMsg = "Incorrect room password!";
                    return false;
                }
                if (_clients.Count >= MaxUsers && MaxUsers > 0)
                {
                    errorMsg = "Room is full!";
                    return false;
                }

                _clients.Add(client);
                errorMsg = "";
                return true;
            }
        }

        public void RemoveClient(ClientHandler client)
        {
            lock (_lock)
            {
                _clients.Remove(client);
            }
        }

        public bool IsEmpty()
        {
            lock (_lock)
            {
                return _clients.Count == 0;
            }
        }

        public void Broadcast(Packet packet)
        {
            lock (_lock)
            {
                foreach (var client in _clients)
                {
                    client.Send(packet);
                }
            }
        }

        public List<string> GetUsers()
        {
            lock (_lock)
            {
                var list = new List<string>();
                foreach (var c in _clients) list.Add(c.Username);
                return list;
            }
        }
    }
}
