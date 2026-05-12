using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface INetworkClientService
{
    void StartClient(string address);

    void SubscribeToMessage(ServerMessageType messageType);
}
