using System.Collections.Generic;
using Game.Scripts.Interfaces;
using Game.Scripts.Services;
using UnityEngine;

namespace Game.Scripts.Bullets
{
    public class BulletsLifeCycleManager: MonoBehaviour
    {
        [SerializeField] SceneViewsService _service;
        private IBulletSpawner _spawner;
        private List<ISpawnedBulletListener> _spawnedListeners = new ();
        private List<ITriggeredBulletListener> _triggeredListeners = new ();
        private List<BulletData> _bullets = new();
        
        private void Start()
        {
            _spawnedListeners = _service.GetListeners<ISpawnedBulletListener>();
            _triggeredListeners = _service.GetListeners<ITriggeredBulletListener>();
            _spawner = _service.GetService<IBulletSpawner>();
            
            _spawner.OnBulletSpawned += SubscribeAndSpawn;
        }

        private void OnDestroy()
        {
            _spawner.OnBulletSpawned -= SubscribeAndSpawn;

            foreach (var bullet in _bullets)
            {
                bullet.OnTriggerEntered -= OnTriggerEntered;
            }
        }

        private void SubscribeAndSpawn(BulletData bullet)
        {
            OnSpawn(bullet);
            
            _bullets.Add(bullet);
            bullet.OnTriggerEntered += OnTriggerEntered;
        }

        private void OnTriggerEntered(BulletData bullet, Collider2D other)
        {
            foreach (var triggeredBulletListener in _triggeredListeners)
            {
                triggeredBulletListener.OnBulletTriggered(bullet, other);
            }
        }

        private void OnSpawn(BulletData bullet)
        {
            foreach (var spawnedBulletListener in _spawnedListeners)
            {
                spawnedBulletListener.OnBulletSpawned(bullet);
            }
        }
    }
}