using System;
using Coins;
using DI;
using Modules;
using UnityEngine;
using Zenject;

namespace Listeners.Collisions
{
    public class CoinsCollisionDetector: IInitializable, IDisposable, ICollisionDetector
    {
        public event Action<Coin> OnCollisionDetected;
        private ICoinsStorage _storage;
        private ISnake _snake;
        private ICoinsCollsionListener[] _listeners;

        public CoinsCollisionDetector(ICoinsStorage storage, ISnake snake, ICoinsCollsionListener[] listeners)
        {
            _storage = storage;
            _snake = snake;
            _listeners = listeners;
        }

        void IInitializable.Initialize()
        {
            _snake.OnMoved += CollisionCheck;
        }

        void IDisposable.Dispose()
        {
            _snake.OnMoved -= CollisionCheck;
        }

        private void CollisionCheck(Vector2Int position)
        {
            if(_storage.Coins.Count <= 0)
                return;
            
            foreach (var coin in _storage.Coins)
            {
                if (coin.Position == position)
                {
                    OnCollisionEntered(coin);
                    return;
                }
            }
        }

        private void OnCollisionEntered(Coin coin)
        {
            foreach (var listener in _listeners)
            {
                OnCollisionDetected?.Invoke(coin);
                listener.OnCollisionEntered(coin);   
            }
        }
    }
}