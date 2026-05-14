using Game.Scripts.ShipBase;

namespace Game.Scripts.Interfaces
{
    public interface IEnemySpawnedListener
    {
        void OnEnemySpawned(ShipController enemy);
    }
}