using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface INetworkManager
{
    void StartServer();
    void StartClient();
    void SetAddress(string address);
}
