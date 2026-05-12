using UnityEngine;
using Zenject;

public class MainInstaller : MonoInstaller
{
    [SerializeField] private MainNetworkManager _mainNetworkManager;

    public override void InstallBindings()
    {
        Container.Bind<INetworkManager>()
            .To<MainNetworkManager>()
            .FromInstance(_mainNetworkManager);

        Container.Bind<INetworkServerService>()
            .To<MirrorServerService>()
            .AsSingle();

        Container.Bind<INetworkClientService>()
            .To<MirrorClientService>()
            .AsSingle();
    }
}