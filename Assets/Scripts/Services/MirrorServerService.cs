using Mirror;
using System.Collections.Generic;

public class MirrorServerService : INetworkServerService
{
    private readonly INetworkManager _networkManager;

    private readonly Dictionary<ServerMessageType, HashSet<NetworkConnectionToClient>> _subscriptions = new();

    private readonly List<ServerMessageType> _messageOnSubscribe = new()
    {
        ServerMessageType.Hello
    };

    public MirrorServerService(INetworkManager networkManager)
    {
        _networkManager = networkManager;
    }

    public void StartServer()
    {
        NetworkServer.RegisterHandler<SubscribeMessage>(OnSubscribeToMessage);   
        _networkManager.StartServer();
    }

    public void SendMessage(ServerMessageType messageType)
    {
        if (_subscriptions.TryGetValue(messageType, out var subscriptions) && subscriptions != null) 
        {
            foreach (var subscription in subscriptions) 
            {
                SendMessage(subscription, messageType);
            }
        }
    }


    private void OnSubscribeToMessage(NetworkConnectionToClient conn, SubscribeMessage msg)
    {
        if (!_subscriptions.TryGetValue(msg.MessageType, out var subscriptions) || subscriptions == null) 
        {
            _subscriptions[msg.MessageType] = new();
        }

        _subscriptions[msg.MessageType].Add(conn);

        if (_messageOnSubscribe.Contains(msg.MessageType))
            SendMessage(conn, msg.MessageType);        
    }

    private void SendMessage(NetworkConnectionToClient conn, ServerMessageType type) 
    {
        switch (type) 
        {
            case ServerMessageType.Hello:
                conn.Send<HelloMessage>(new()
                {
                    Message = "Hello, Client!"
                });
                break;
            default: break;
        }
    }
}
