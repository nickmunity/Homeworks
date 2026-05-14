using System;
using System.Collections.Generic;
using Game.Scripts.Interfaces;
using Game.Scripts.ShipBase;
using Modules.Utils;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Game.Scripts.Enemy
{
    // +
    public sealed class EnemyFactory : MonoBehaviour, IEnemyDiedListener
    {
        public event Action<ShipController> OnEnemySpawned;
        public bool CanSpawn = true;
        
        [Header("Spawn")]
        [SerializeField]
        private float _minSpawnCooldown = 2;

        [SerializeField]
        private float _maxSpawnCooldown = 3;
        
        private float _spawnCooldown;
        private float _spawnTime;
        
        [Header("Pool")]
        [SerializeField]
        private Enemy _prefab;

        [SerializeField]
        private Transform _container;
        
        private readonly Queue<Enemy> _enemies = new();
        
        [Header("Points")]
        [SerializeField]
        private Transform[] _spawnPositions;
        
        [SerializeField]
        private Transform[] _attackPositions;
        
        private int _spawnIndex;
        private int _attackIndex;
        
        
        private int _destroyedEnemies;
        
        private void Awake()
        {
            _spawnPositions.Shuffle();
            _attackPositions.Shuffle();
        }
        
        private void Start()
        {
            ResetSpawnCooldown();
        }

        private void FixedUpdate()
        {
            float time = Time.fixedTime;
            if (time - _spawnTime < _spawnCooldown || !CanSpawn)
                return;
            
            if (_enemies.TryDequeue(out Enemy enemy))
                enemy.gameObject.SetActive(true);
            else
                enemy = Instantiate(_prefab, _container);

            enemy.transform.position = NextSpawnPosition();
            enemy.Destination = NextDestination();
            enemy.currentHealth = enemy.config.Health;
            
            ResetSpawnCooldown();
            
            OnEnemySpawned?.Invoke(enemy);
        }

        private void ResetSpawnCooldown()
        {
            _spawnCooldown = Random.Range(_minSpawnCooldown, _maxSpawnCooldown);
            _spawnTime = Time.fixedTime;
        }

        private Vector3 NextSpawnPosition()
        {
            if (_spawnIndex >= _spawnPositions.Length)
            {
                _spawnPositions.Shuffle();
                _spawnIndex = 0;
            }

            return _spawnPositions[_spawnIndex++].position;
        }

        private Vector3 NextDestination()
        {
            if (_attackIndex >= _attackPositions.Length)
            {
                _attackPositions.Shuffle();
                _attackIndex = 0;
            }

            return _attackPositions[_attackIndex++].position;
        }

        public void OnEnemyDied(ShipController enemy)
        {
            _enemies.Enqueue(enemy as Enemy);
        }
    }
}