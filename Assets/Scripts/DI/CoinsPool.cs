using Modules;
using UnityEngine;
using Zenject;

namespace DI
{
    public class CoinsPool: MonoMemoryPool<Coin>
    {
        protected override void OnSpawned(Coin coin)
        {
            coin.Generate();
            coin.gameObject.SetActive(true);
        }

        protected override void OnDespawned(Coin coin)
        {
            coin.gameObject.SetActive(false);
            coin.Position = Vector2Int.zero;
        }
    }
}