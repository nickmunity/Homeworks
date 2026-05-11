using Modules;

namespace Listeners.Collisions
{
    public class CollisionListener_ExpandSnake: ICoinsCollsionListener
    {
        private ISnake _snake;

        public CollisionListener_ExpandSnake(ISnake snake)
        {
            _snake = snake;
        }

        void ICoinsCollsionListener.OnCollisionEntered(Coin coin)
        {
            _snake.Expand(coin.Bones);
        }
    }
}