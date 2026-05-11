using System;
using System.Collections.Generic;
using Modules;

namespace Coins
{
    public class CoinsStorage: ICoinsStorage
    {
        public event Action OnCoinsCollected;
        private List<Coin> _coins = new ();

        public List<Coin> Coins => _coins;

        public void AddCoins(Coin coin)
        {
            Coins.Add(coin);
        }

        public void RemoveCoin(Coin coin)
        {
            _coins.Remove(coin);
            
            if (_coins.Count == 0)
                OnCoinsCollected?.Invoke();
        }
    }
}