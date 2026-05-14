using Game.Scripts.ShipBase;

namespace Game.Scripts.Interfaces
{
    public interface IEnemyDiedListener
    {
        void OnEnemyDied(ShipController enemy);
    }
}