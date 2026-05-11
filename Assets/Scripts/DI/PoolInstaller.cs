using Modules;
using UnityEngine;
using Zenject;

namespace DI
{
    public class PoolInstaller: MonoInstaller
    {
        [SerializeField] private Coin _prefab;
        [SerializeField] private int _initPoolSize = 9;

        public override void InstallBindings()
        {
            Container.BindMemoryPool<Coin, CoinsPool>()
                .WithInitialSize(_initPoolSize)
                .FromComponentInNewPrefab(_prefab)
                .UnderTransformGroup("Coins");
        }
    }
}