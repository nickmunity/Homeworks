using Game.Scripts.Bullets;
using UnityEngine;

namespace Game.Scripts.Interfaces
{
    public interface ITriggeredBulletListener: IBulletListener
    {
        void OnBulletTriggered(BulletData bullet, Collider2D other);
    }
}