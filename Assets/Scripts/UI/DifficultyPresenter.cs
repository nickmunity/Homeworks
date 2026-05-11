using System;
using Modules;
using SnakeGame;
using Zenject;

namespace UI
{
    public class DifficultyPresenter: IInitializable, IDisposable
    {
        IDifficulty _difficulty;
        IGameUI _ui;

        public DifficultyPresenter(IDifficulty difficulty, IGameUI ui)
        {
            _difficulty = difficulty;
            _ui = ui;
        }


        void IInitializable.Initialize()
        {
            SetLevelText();
            _difficulty.OnStateChanged += SetLevelText;
        }

        void IDisposable.Dispose()
        {
            _difficulty.OnStateChanged -= SetLevelText;
        }

        private void SetLevelText()
        {
            _ui.SetDifficulty(_difficulty.Current, _difficulty.Max);
        }
    }
}