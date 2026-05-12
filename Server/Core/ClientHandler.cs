using System;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using Shared;

namespace Server
{
    public class ClientHandler
    {
        private TcpClient _client;
        private NetworkStream _stream;
        private ServerManager _server;
        public string Username { get; private set; }
        public Room CurrentRoom { get; set; }

        public ClientHandler(TcpClient client, ServerManager server)
        {
            _client = client;
            _server = server;
            _stream = client.GetStream();

            Thread t = new Thread(ReceiveLoop);
            t.IsBackground = true;
            t.Start();
        }

        private void ReceiveLoop()
        {
            try
            {
                while (true)
                {
                    Packet packet = PacketHelper.ReceivePacket(_stream);
                    if (packet == null) break;

                    ProcessPacket(packet);
                }
            }
            catch { }
            finally { Disconnect(false); }
        }

        private void ProcessPacket(Packet packet)
        {
            if (packet.Type == PacketType.Login)
            {
                if (_server.TryLogin(this, packet.Sender))
                {
                    Username = packet.Sender;
                    Console.WriteLine($"[{Username}] connected.");
                    Send(new Packet { Type = PacketType.LoginSuccess, Content = "Logged in successfully." });
                }
                else
                {
                    Send(new Packet { Type = PacketType.LoginFailed, Content = "Username already exists!" });
                }
            }
            else if (packet.Type == PacketType.CreateRoom)
            {
                Console.WriteLine($"[{Username}] requested to create room '{packet.RoomName}'");
                if (_server.TryCreateRoom(packet.RoomName, packet.RoomPassword, packet.MaxUsers, Username, out string error))
                {
                    Send(new Packet { Type = PacketType.RoomSuccess, RoomName = packet.RoomName, Content = $"Room '{packet.RoomName}' created successfully. You can join it now." });
                }
                else
                {
                    Send(new Packet { Type = PacketType.RoomError, Content = error });
                }
            }
            else if (packet.Type == PacketType.JoinRoom)
            {
                Console.WriteLine($"[{Username}] requested to join room '{packet.RoomName}'");
                Room room = _server.GetRoom(packet.RoomName);
                if (room == null)
                {
                    Send(new Packet { Type = PacketType.RoomError, Content = "Room not found." });
                    return;
                }

                if (CurrentRoom != null) 
                {
                    Room oldRoom = CurrentRoom;
                    oldRoom.RemoveClient(this);
                    oldRoom.Broadcast(new Packet { Type = PacketType.PublicMessage, Sender = "System", Content = $"{Username} left the room." });
                }

                if (room.TryAddClient(this, packet.RoomPassword, out string joinError))
                {
                    CurrentRoom = room;
                    // Chú ý gửi kèm RoomName về cho UI
                    Send(new Packet { Type = PacketType.RoomSuccess, RoomName = room.Name, Content = $"Joined room '{packet.RoomName}'" });
                    
                    // Lấy và gửi lịch sử chat (50 tin mới nhất)
                    var history = _server.MessageRepo?.GetMessages(CurrentRoom.Name, int.MaxValue, 50);
                    if (history != null)
                    {
                        foreach (var msg in history)
                        {
                            Send(msg);
                        }
                    }

                    CurrentRoom.Broadcast(new Packet 
                    { 
                        Type = PacketType.PublicMessage, 
                        Sender = "System", 
                        Content = $"{Username} joined the room!" 
                    });
                }
                else
                {
                    Send(new Packet { Type = PacketType.RoomError, Content = joinError });
                }
            }
            else if (packet.Type == PacketType.HistoryRequest)
            {
                if (CurrentRoom != null)
                {
                    var history = _server.MessageRepo?.GetMessages(CurrentRoom.Name, packet.MessageId, 50);
                    if (history != null)
                    {
                        foreach (var msg in history) Send(msg);
                    }
                }
            }
            else if (packet.Type == PacketType.DeleteRoom)
            {
                if (CurrentRoom != null && CurrentRoom.OwnerName == Username)
                {
                    Console.WriteLine($"[{Username}] requested to delete their room '{CurrentRoom.Name}'");
                    Room roomToDelete = CurrentRoom;
                    // Báo cho mọi người trong phòng biết
                    roomToDelete.Broadcast(new Packet { Type = PacketType.RoomDeleted, Content = "Room has been closed by the owner." });
                    
                    // Force delete room from ServerManager
                    _server.DeleteRoomForcefully(roomToDelete);
                }
                else
                {
                    Send(new Packet { Type = PacketType.RoomError, Content = "You are not the owner of this room." });
                }
            }
            else if (packet.Type == PacketType.PublicMessage)
            {
                if (CurrentRoom != null)
                {
                    // Lưu tin nhắn vào Database
                    _server.MessageRepo?.SaveMessage(CurrentRoom.Name, Username, packet.Content);
                    CurrentRoom.Broadcast(packet);
                }
                else
                {
                    Send(new Packet { Type = PacketType.RoomError, Content = "You are not in a room yet." });
                }
            }
        }

        public void Send(Packet packet)
        {
            try { PacketHelper.SendPacket(_stream, packet); } catch { }
        }

        public void Disconnect(bool serverShutdown)
        {
            if (!serverShutdown)
            {
                Console.WriteLine($"[{Username ?? "Unknown"}] disconnected.");
                _server.RemoveGlobalClient(this);
            }
            try { _stream?.Close(); } catch { }
            try { _client?.Close(); } catch { }
        }
    }
}
