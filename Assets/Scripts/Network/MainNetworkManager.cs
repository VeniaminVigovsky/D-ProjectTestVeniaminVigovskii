using Mirror;

public class MainNetworkManager : NetworkManager, INetworkManager
{
    public void SetAddress(string address)
    {
        networkAddress = address;
    }
}
