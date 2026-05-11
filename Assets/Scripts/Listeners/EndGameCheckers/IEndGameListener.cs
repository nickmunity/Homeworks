using System;

namespace Listeners.EndGameCheckers
{
    public interface IEndGameListener
    {
        public event Action<bool> OnEndGame;
    }
}