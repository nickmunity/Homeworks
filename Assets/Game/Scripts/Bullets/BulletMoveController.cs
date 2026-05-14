using Game.Scripts.Interfaces;
using UnityEngine;

namespace Game.Scripts.Bullets
{
    public class BulletMoveController: MonoBehaviour, ISpawnedBulletListener, ITriggeredBulletListener
    {
        [SerializeField] 
        private BulletsMover _mover;
        [SerializeField]
        private BulletsPool _pool;

        public void Awake()
        {
            _mover.OnBulletUnderBound += ReturnToPool;
            Debug.Log("MoverController: Awake called");
        }
        
        public void OnDestroy()
        {
            _mover.OnBulletUnderBound -= ReturnToPool;
            
        }

        private void ReturnToPool(BulletData bullet)
        {
            _pool.Add(bullet);
        }

        public void OnBulletSpawned(BulletData bullet)
        {
            _mover.AddToMoveList(bullet);
        }

        public void OnBulletTriggered(BulletData bullet, Collider2D other)
        {
            _mover.RemoveFromMoveList(bullet);
        }
    }
}