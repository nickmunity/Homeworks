using System;
using Modules;

namespace InputSystem
{
    public interface IInputListener
    {
        public event Action<SnakeDirection> OnDirectionChange;
    }
}