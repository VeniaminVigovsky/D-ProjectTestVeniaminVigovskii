using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using Zenject;

public class EntryPoint : MonoBehaviour
{
    [SerializeField] private bool _isServer;
    [SerializeField] private string _address = "localhost";

    private INetworkServerService _serverService;
    private INetworkClientService _clientService;

    [Inject]
    public void Construct(INetworkServerService serverService, INetworkClientService clientService)
    {
        _serverService = serverService;
        _clientService = clientService;
    }

    private async void Start()
    {
        if (_isServer)
        {
            _serverService.StartServer();
        }
        else
        {
            await ConnectClient();
            _clientService.SubscribeToMessage(ServerMessageType.Hello);
        }
    }

    private async Task ConnectClient()
    {
        _clientService.StartClient(_address);
        while (!Mirror.NetworkClient.isConnected)
        {
            await Task.Yield();
        }
    }
}
