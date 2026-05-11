using System;
using Modules;
using UnityEngine;
using Zenject;

namespace Listeners.EndGameCheckers
{
    public class EndGameListener_OnSelfCollided: IInitializable, IDisposable, IEndGameListener
    {
        public event Action<bool> OnEndGame;
        private ISnake _snake;
        private const bool DEFEAT = false;

        public EndGameListener_OnSelfCollided(ISnake snake)
        {
            _snake = snake;
        }

        void IInitializable.Initialize()
        {
            _snake.OnSelfCollided += OnDefeat;
        }
        
        void IDisposable.Dispose()
        {
            _snake.OnSelfCollided -= OnDefeat;
        }

        private void OnDefeat()
        {
            Debug.Log("Defeat OnSelf");
            OnEndGame?.Invoke(DEFEAT);
        }
    }
}