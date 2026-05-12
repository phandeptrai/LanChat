namespace Server
{
    using System.Collections.Generic;

    public interface IMessageRepository
    {
        void SaveMessage(string roomName, string sender, string message);
        void SaveRoom(Room room);
        void DeleteRoom(string roomName);
        List<Room> LoadAllRooms();
        List<Shared.Packet> GetMessages(string roomName, int lastId, int limit = 50);
    }
}
