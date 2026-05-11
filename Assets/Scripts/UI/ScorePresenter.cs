using System;
using Modules;
using SnakeGame;
using Zenject;

namespace UI
{
    public class ScorePresenter: IInitializable, IDisposable
    {
        private IGameUI _ui;
        private IScore _counter;

        public ScorePresenter(IGameUI ui, IScore counter)
        {
            _ui = ui;
            _counter = counter;
        }

        void IInitializable.Initialize()
        {
            SetScoreView(0);
            _counter.OnStateChanged += SetScoreView;
        }

        void IDisposable.Dispose()
        {
            _counter.OnStateChanged -= SetScoreView;
        }

        private void SetScoreView(int currentScore)
        {
            _ui.SetScore(currentScore.ToString());
        }
    }
}