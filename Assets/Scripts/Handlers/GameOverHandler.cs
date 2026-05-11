using System;
using Listeners;
using Listeners.EndGameCheckers;
using Modules;
using SnakeGame;
using Zenject;

namespace Handlers
{
    public class GameOverHandler: IGameOverHandler, IInitializable, IDisposable
    {
        private IEndGameListener[] _listeners;
        private ISnake _snake;
        private IGameUI _gameUI;

        public GameOverHandler(IEndGameListener[] listeners, ISnake snake, IGameUI gameUI)
        {
            _listeners = listeners;
            _snake = snake;
            _gameUI = gameUI;
        }
        
        void IInitializable.Initialize()
        {
            foreach (var listener in _listeners)
            {
                listener.OnEndGame += ShowGameOverScreen;
            }
        }

        void IDisposable.Dispose()
        {
            foreach (var listener in _listeners)
            {
                listener.OnEndGame -= ShowGameOverScreen;
            }
        }

        private void ShowGameOverScreen(bool isWin)
        {
            if (isWin)
            {
                ShowWinScreen();
            }
            else
            {
                ShowLoseScreen();
            }
        }

        public void ShowWinScreen()
        {
            DeactivateSnake();
            _gameUI.GameOver(true);
        }

        public void ShowLoseScreen()
        {
            DeactivateSnake();
            _gameUI.GameOver(false);
        }

        private void DeactivateSnake()
        {
            _snake.SetSpeed(0);
        }
    }
}