using System;
using Modules;
using UnityEngine;
using Zenject;

namespace InputSystem
{
    public class InputListener: ITickable, IInputListener
    {
        public event Action<SnakeDirection> OnDirectionChange;
        SnakeDirection _snakeDirection;


        public void Tick()
        {
            var direction = _snakeDirection switch
            {
                _ when Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow) => SnakeDirection.UP,
                _ when Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow) => SnakeDirection.DOWN,
                _ when Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow) => SnakeDirection.LEFT,
                _ when Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow) => SnakeDirection.RIGHT,
                _ => _snakeDirection
            };

            if (direction != _snakeDirection)
            {
                OnDirectionChange?.Invoke(direction);
                _snakeDirection = direction;
            }
        }
    }
}