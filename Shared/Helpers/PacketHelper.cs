using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Web.Script.Serialization;

namespace Shared
{
    public static class PacketHelper
    {
        private static readonly JavaScriptSerializer Serializer = new JavaScriptSerializer() { MaxJsonLength = 15 * 1024 * 1024 };
        private const int MAX_PACKET_SIZE = 15 * 1024 * 1024; // 15MB

        public static void SendPacket(NetworkStream stream, Packet packet)
        {
            string json = Serializer.Serialize(packet);
            byte[] rawBytes = Encoding.UTF8.GetBytes(json);
            
            // Mã hóa dữ liệu bằng AES-256
            byte[] payloadBytes = AesHelper.Encrypt(rawBytes);

            int networkOrderLen = IPAddress.HostToNetworkOrder(payloadBytes.Length);
            byte[] lengthBytes = BitConverter.GetBytes(networkOrderLen);

            stream.Write(lengthBytes, 0, 4);
            stream.Write(payloadBytes, 0, payloadBytes.Length);
        }

        public static Packet ReceivePacket(NetworkStream stream)
        {
            byte[] lengthBytes = new byte[4];
            int headerReadTotal = 0;

            while (headerReadTotal < 4)
            {
                int read = stream.Read(lengthBytes, headerReadTotal, 4 - headerReadTotal);
                if (read == 0) return null;
                headerReadTotal += read;
            }

            int networkOrderLen = BitConverter.ToInt32(lengthBytes, 0);
            int payloadLength = IPAddress.NetworkToHostOrder(networkOrderLen);

            if (payloadLength <= 0 || payloadLength > MAX_PACKET_SIZE) return null;

            byte[] payloadBytes = new byte[payloadLength];
            int payloadReadTotal = 0;

            while (payloadReadTotal < payloadLength)
            {
                int read = stream.Read(payloadBytes, payloadReadTotal, payloadLength - payloadReadTotal);
                if (read == 0) return null;
                payloadReadTotal += read;
            }

            try 
            { 
                // Giải mã dữ liệu AES-256
                byte[] rawBytes = AesHelper.Decrypt(payloadBytes);
                string json = Encoding.UTF8.GetString(rawBytes);
                return Serializer.Deserialize<Packet>(json); 
            }
            catch { return null; }
        }
    }
}
