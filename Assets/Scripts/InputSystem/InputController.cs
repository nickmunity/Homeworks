using System;
using Modules;
using UnityEngine;
using Zenject;

namespace InputSystem
{
    public class InputController: IDisposable, IInitializable
    {
        IInputListener _inputListener;
        ISnake _snake;
        private bool _canMove = true;
        private SnakeDirection _direction;

        public InputController(IInputListener inputListener, ISnake snake)
        {
            _inputListener = inputListener;
            _snake = snake;
        }

        void IInitializable.Initialize()
        {
            _inputListener.OnDirectionChange += Move;
            _snake.OnMoved += OnCanMove;
        }

        void IDisposable.Dispose()
        {
            _inputListener.OnDirectionChange -= Move;
            _snake.OnMoved += OnCanMove;
        }

        private void Move(SnakeDirection direction)
        {
            if (!_canMove || _direction == direction )
                return;

            _canMove = false;
            _direction = direction;
            _snake.Turn(direction);
        }
        
        private void OnCanMove(Vector2Int _)
        {
            _canMove = true;
        }
    }
}