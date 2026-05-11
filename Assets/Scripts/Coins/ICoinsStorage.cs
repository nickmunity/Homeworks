using System;
using System.Collections.Generic;
using Modules;

namespace Coins
{
    public interface ICoinsStorage
    {
        public event Action OnCoinsCollected;
        void AddCoins(Coin coin);
        void RemoveCoin(Coin coin);
        List<Coin> Coins { get; }
    }
}