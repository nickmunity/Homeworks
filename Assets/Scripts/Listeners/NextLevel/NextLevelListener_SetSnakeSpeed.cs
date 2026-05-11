using Modules;

namespace Listeners.NextLevel
{
    public class NextLevelListener_SetSnakeSpeed: INextLevelListener
    {
        private ISnake _snake;

        public NextLevelListener_SetSnakeSpeed(ISnake snake)
        {
            _snake = snake;
        }

        public void OnNextLevel(int level)
        {
            _snake.SetSpeed(level);
        }
    }
}