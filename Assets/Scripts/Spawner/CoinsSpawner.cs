using System;
using DI;
using Modules;
using SnakeGame;
using UnityEngine;

namespace Spawner
{
    public class CoinsSpawner: ICoinsSpawner
    {
        public event Action<Coin> OnSpawned;
        private Transform _worldTransform;
        private CoinsPool _pool;
        private IWorldBounds _world;

        public CoinsSpawner(CoinsPool pool, Transform worldTransform, IWorldBounds world)
        {
            _pool = pool;
            _worldTransform = worldTransform;
            _world = world;
        }

        void ICoinsSpawner.SpawnCoins(int amount)
        {
            for (int i = 0; i < amount; i++)
            {
                var coin = _pool.Spawn();
                var position = _world.GetRandomPosition();
                coin.Position = position;
                OnSpawned?.Invoke(coin);
            }
        }

        void ICoinsSpawner.DespawnCoin(Coin coin)
        {
            _pool.Despawn(coin);
        }
    }
}