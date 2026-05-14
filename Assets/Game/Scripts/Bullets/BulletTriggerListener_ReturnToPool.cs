using Game.Scripts.Interfaces;
using UnityEngine;

namespace Game.Scripts.Bullets
{
    public class BulletTriggerListener_ReturnToPool: MonoBehaviour, ITriggeredBulletListener
    {
        [SerializeField]
        private BulletsPool _pool;
        
        public void OnBulletTriggered(BulletData bullet, Collider2D other)
        {
            _pool.Add(bullet);
        }
    }
}