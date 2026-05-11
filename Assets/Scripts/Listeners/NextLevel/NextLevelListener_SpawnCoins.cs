using Spawner;

namespace Listeners.NextLevel
{
    public class NextLevelListener_SpawnCoins: INextLevelListener
    {
        private ICoinsSpawner _spawner;

        public NextLevelListener_SpawnCoins(ICoinsSpawner spawner)
        {
            _spawner = spawner;
        }

        public void OnNextLevel(int level)
        {
            _spawner.SpawnCoins(level);
        }
    }
}