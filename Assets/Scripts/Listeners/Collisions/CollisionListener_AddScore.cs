using Modules;

namespace Listeners.Collisions
{
    public class CollisionListener_AddScore: ICoinsCollsionListener
    {
        private IScore _counter;

        public CollisionListener_AddScore(IScore counter)
        {
            _counter = counter;
        }
        
        public void OnCollisionEntered(Coin coin)
        {
            _counter.Add(coin.Score);
        }
    }
}