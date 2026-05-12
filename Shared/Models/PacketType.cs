namespace Shared
{
    public enum PacketType
    {
        Login = 1,
        LoginSuccess = 2,
        LoginFailed = 3,
        Disconnect = 4,

        CreateRoom = 5,
        JoinRoom = 6,
        LeaveRoom = 7,
        RoomSuccess = 8,
        RoomError = 9,
        RoomList = 10,

        PublicMessage = 11,
        PrivateMessage = 12,
        
        DeleteRoom = 13,
        RoomDeleted = 14,
        
        HistoryRequest = 15,
        HistoryResponse = 16
    }
}
