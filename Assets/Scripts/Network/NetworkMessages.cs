using Mirror;

public enum ServerMessageType
{
    Hello
}

public struct SubscribeMessage : NetworkMessage
{
    public ServerMessageType MessageType;
}

public struct HelloMessage : NetworkMessage
{
    public string Message;
}
