using Mirror;
using UnityEngine;

public class MirrorClientService : INetworkClientService
{
    private readonly INetworkManager _manager;

    public MirrorClientService(INetworkManager manager)
    {
        _manager = manager;
    }

    public void StartClient(string address)
    {
        NetworkClient.RegisterHandler<HelloMessage>(OnHelloMessage);
        _manager.SetAddress(address);
        _manager.StartClient();
    }

    public void SubscribeToMessage(ServerMessageType messageType)
    {
        NetworkClient.Send<SubscribeMessage>(new()
        {
            MessageType = messageType,
        });
    }

    private void OnHelloMessage(HelloMessage msg)
    {
        Debug.Log(msg);
    }
}
