using System.Collections.Generic;
using Game.Scripts.Interfaces;
using Game.Scripts.Services;
using Game.Scripts.ShipBase;
using UnityEngine;

namespace Game.Scripts.Enemy
{
    public class EnemyLifeCycleManager: MonoBehaviour
    {
        [SerializeField] private SceneViewsService _service;
        [SerializeField] private EnemyFactory _factory;
        private List<IEnemyDiedListener> _diedListeners = new ();
        private List<IEnemySpawnedListener> _spawnedListener = new ();
        private List<ShipController> _enemies = new ();

        private void Start()
        {
            _diedListeners = _service.GetListeners<IEnemyDiedListener>();
            _spawnedListener = _service.GetListeners<IEnemySpawnedListener>();
            
            _factory.OnEnemySpawned += EnemySpawned;
        }

        private void OnDestroy()
        {
            _factory.OnEnemySpawned -= EnemySpawned;
        }

        private void EnemySpawned(ShipController enemy)
        {
            _enemies.Add(enemy);
            enemy.OnDead += OnEnemyDead;
            OnSpawn(enemy);
        }

        private void OnSpawn(ShipController ship)
        {
            foreach (var listener  in _spawnedListener)
            {
                listener.OnEnemySpawned(ship);
            }
        }

        private void OnEnemyDead()
        {
            var ship = DiedEnemy();

            foreach (var listener in _diedListeners)
            {
                listener.OnEnemyDied(ship);
            }
        }

        private ShipController DiedEnemy()
        {
            foreach (var ship in _enemies)
            {
                if(ship.currentHealth <=0) 
                    return ship;
            }
            
            return null;
        }
    }
}