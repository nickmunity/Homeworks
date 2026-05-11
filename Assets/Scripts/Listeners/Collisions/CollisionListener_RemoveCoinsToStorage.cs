using Coins;
using Modules;

namespace Listeners.Collisions
{
    public class CollisionListener_RemoveCoinsToStorage: ICoinsCollsionListener
    {
        private ICoinsStorage _storage;

        public CollisionListener_RemoveCoinsToStorage(ICoinsStorage storage)
        {
            _storage = storage;
        }

        public void OnCollisionEntered(Coin coin)
        {
            _storage.RemoveCoin(coin);
        }
    }
}