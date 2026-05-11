using System;
using Coins;
using Modules;
using Spawner;
using Zenject;

namespace Listeners.Spawned
{
    public class SpawnCoinListener_AddCoinToStorage: IInitializable, IDisposable
    {
        private ICoinsSpawner _spawner;
        private ICoinsStorage _storage;

        public SpawnCoinListener_AddCoinToStorage(ICoinsSpawner spawner, ICoinsStorage storage)
        {
            _spawner = spawner;
            _storage = storage;
            _spawner.OnSpawned += AddCoinToStorage;
        }

        void IInitializable.Initialize()
        {
            
        }

        void IDisposable.Dispose()
        {
            _spawner.OnSpawned -= AddCoinToStorage;
        }
        
        private void AddCoinToStorage(Coin coin)
        {
            _storage.AddCoins(coin);
        }
    }
}