using System;
using Game.Scripts.Bullets;

namespace Game.Scripts.Interfaces
{
    public interface IBulletSpawner: ISpawner
    {
        public event Action<BulletData> OnBulletSpawned;
        void Spawn(BulletParameters parameters);
    }
}