using System;
using Modules;

namespace Coins
{
    public interface ICollisionDetector
    {
        event Action<Coin> OnCollisionDetected;
    }
}