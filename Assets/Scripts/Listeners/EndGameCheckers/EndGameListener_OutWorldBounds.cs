using System;
using Modules;
using SnakeGame;
using UnityEngine;
using Zenject;

namespace Listeners.EndGameCheckers
{
    public class EndGameListener_OutWorldBounds: IInitializable, IDisposable, IEndGameListener
    {
        public event Action<bool> OnEndGame;
        private ISnake _snake;
        private IWorldBounds _worldBounds;
        private const bool DEFEAT = false;

        public EndGameListener_OutWorldBounds(ISnake snake, IWorldBounds worldBounds)
        {
            _snake = snake;
            _worldBounds = worldBounds;
        }

        void IInitializable.Initialize()
        {
            _snake.OnMoved += CheckBorders;
        }
        
        void IDisposable.Dispose()
        {
            _snake.OnMoved -= CheckBorders;
        }

        private void CheckBorders(Vector2Int position)
        {
            if(_worldBounds.IsInBounds(position))
                return;
            
            OnEndGame?.Invoke(DEFEAT);
        }
    }
}