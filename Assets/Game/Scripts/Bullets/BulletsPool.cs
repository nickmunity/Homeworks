using System.Collections.Generic;
using UnityEngine;

namespace Game.Scripts.Bullets
{
    public class BulletsPool: MonoBehaviour
    {
        [SerializeField]
        private Transform _container;
        [SerializeField]
        private BulletData _prefab;
        [SerializeField] 
        private int _capacity;
        private readonly Stack<BulletData> _pool = new();

        private void Awake()
        {
            AddBulletsInPool(_capacity);
        }
        
        private void AddBulletsInPool(int count)
        {
            for (var i = 0; i < count; i++)
            {
                BulletData bullet = Instantiate(_prefab, _container);
                bullet.gameObject.SetActive(false);
                _pool.Push(bullet);
            }
        }

        public void Add(BulletData bullet)
        {
            bullet.gameObject.SetActive(false);
            _pool.Push(bullet);
        }

        public BulletData Get()
        {
            var canTake = _pool.TryPop(out BulletData prefab);

            if (canTake)
            {
                return prefab;
            }
            
            return Instantiate(_prefab, _container);
        }
    }
}