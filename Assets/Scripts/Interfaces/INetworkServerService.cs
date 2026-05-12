using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface INetworkServerService 
{
    void StartServer();
    void SendMessage(ServerMessageType messageType);
}
