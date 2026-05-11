using System;
using Coins;
using Listeners;
using Listeners.EndGameCheckers;
using Listeners.NextLevel;
using Modules;
using UnityEngine;
using Zenject;

namespace Managers
{
    public class GameManager: IInitializable, IDisposable, IEndGameListener
    {
        public event Action<bool> OnEndGame;
        private ICoinsStorage _storage;
        private INextLevelListener[] _nextLevelListeners;
        private IDifficulty _difficulty;
        private const int FIRST_LEVEL = 1;

        public GameManager(ICoinsStorage storage, INextLevelListener[] nextLevelListeners, IDifficulty difficulty)
        {
            _storage = storage;
            _nextLevelListeners = nextLevelListeners;
            _difficulty = difficulty;
        }

        void IInitializable.Initialize()
        {
            _storage.OnCoinsCollected += EndGameCheck;
            _difficulty.Next(out int level);
            Debug.Log($"Level {level}");
            OnNextLevel(level);
        }

        void IDisposable.Dispose()
        {
            _storage.OnCoinsCollected -= EndGameCheck;
        }

        private void EndGameCheck()
        {
            bool canNextLevel = _difficulty.Next(out int level);

            if (canNextLevel)
            {
                OnNextLevel(level);
            }
            else
            {
                OnEndGame?.Invoke(true);
            }
        }

        private void OnNextLevel(int level)
        {
            foreach (var listener in _nextLevelListeners)
            {
                listener.OnNextLevel(level);
            }
        }
    }
}