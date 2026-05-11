using Modules;
using Spawner;

namespace Listeners.Collisions
{
    public class CollisionListener_ReturnToPool: ICoinsCollsionListener
    {
        private ICoinsSpawner _spawner;

        public CollisionListener_ReturnToPool(ICoinsSpawner spawner)
        {
            _spawner = spawner;
        }

        public void OnCollisionEntered(Coin coin)
        {
            _spawner.DespawnCoin(coin);
        }
    }
}