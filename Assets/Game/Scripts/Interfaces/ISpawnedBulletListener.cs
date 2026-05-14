using Game.Scripts.Bullets;

namespace Game.Scripts.Interfaces
{
    public interface ISpawnedBulletListener
    {
        void OnBulletSpawned(BulletData bullet);
    }
}