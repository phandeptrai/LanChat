using System;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using Shared;

namespace Client
{
    public class SocketClient
    {
        private TcpClient _client;
        private NetworkStream _stream;
        public string Username { get; private set; }
        public bool IsConnected => _client != null && _client.Connected;

        public event Action<Packet> OnPacketReceived;
        public event Action<string> OnLoginFailed;
        public event Action OnLoginSuccess;
        public event Action<string, string> OnRoomSuccess;
        public event Action<string> OnRoomError;
        public event Action<string> OnRoomDeleted;
        public event Action<Packet> OnHistoryResponse;
        public event Action OnDisconnected;

        public void Connect(string ip, int port, string username)
        {
            Username = username;
            _client = new TcpClient();
            _client.Connect(ip, port);
            _stream = _client.GetStream();

            Send(new Packet { Type = PacketType.Login, Sender = Username });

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

                    if (packet.Type == PacketType.LoginFailed)
                    {
                        OnLoginFailed?.Invoke(packet.Content);
                        break; 
                    }
                    else if (packet.Type == PacketType.LoginSuccess)
                    {
                        OnLoginSuccess?.Invoke();
                    }
                    else if (packet.Type == PacketType.RoomSuccess)
                    {
                        OnRoomSuccess?.Invoke(packet.RoomName, packet.Content);
                    }
                    else if (packet.Type == PacketType.RoomError)
                    {
                        OnRoomError?.Invoke(packet.Content);
                    }
                    else if (packet.Type == PacketType.RoomDeleted)
                    {
                        OnRoomDeleted?.Invoke(packet.Content);
                    }
                    else if (packet.Type == PacketType.HistoryResponse)
                    {
                        OnHistoryResponse?.Invoke(packet);
                    }
                    else
                    {
                        OnPacketReceived?.Invoke(packet);
                    }
                }
            }
            catch (IOException)
            {
            }
            finally
            {
                Disconnect();
                OnDisconnected?.Invoke();
            }
        }

        public void Send(Packet packet)
        {
            if (!IsConnected) return;
            try
            {
                PacketHelper.SendPacket(_stream, packet);
            }
            catch
            {
                Disconnect();
                OnDisconnected?.Invoke();
            }
        }

        public void Disconnect()
        {
            try { _stream?.Close(); } catch { }
            try { _client?.Close(); } catch { }
        }
    }
}
