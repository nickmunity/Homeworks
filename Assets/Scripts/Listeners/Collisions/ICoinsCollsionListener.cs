using Modules;

namespace Listeners.Collisions
{
    public interface ICoinsCollsionListener
    {
        void OnCollisionEntered(Coin coin);
    }
}