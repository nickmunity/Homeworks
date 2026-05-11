using System;
using Modules;

namespace Spawner
{
    public interface ICoinsSpawner
    {
        public event Action<Coin> OnSpawned;
        void SpawnCoins(int amount);
        void DespawnCoin(Coin coin);
    }
}