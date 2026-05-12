namespace Shared
{
    public class Packet
    {
        public int ProtocolVersion { get; set; } = 2;
        public PacketType Type { get; set; }
        public string Sender { get; set; }
        public string Content { get; set; }
        
        // Logical Room metadata
        public string RoomName { get; set; }
        public string RoomPassword { get; set; }
        public int MaxUsers { get; set; }
        
        // Pagination & History
        public int MessageId { get; set; }
    }
}
