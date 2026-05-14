using System.Collections.Generic;
using Game.Scripts.Interfaces;
using Game.Scripts.Player;
using Game.Scripts.Services;
using Game.Scripts.ShipBase;
using UnityEngine;

namespace Game.Scripts.Bullets
{
    public class AttackRequestHandler: MonoBehaviour, IEnemySpawnedListener
    {
        [SerializeField] private List<ShipController> _ships = new ();
        [SerializeField] private BulletSpawner _bulletSpawner;
        [SerializeField] private PlayerService _service;

        private void Start()
        {
            AddShip(_service.Player);
        }

        private void OnDestroy()
        {
            foreach (var shipController in _ships)
            {
                shipController.OnFire -= SpawnBullet;
            }
        }

        private void SpawnBullet(ShipController ship)
        {
            var parameters = GetBulletParameters(ship);
            _bulletSpawner.Spawn(parameters);
        }
        
        private BulletParameters GetBulletParameters(ShipController ship)
        {
            if (ship is PlayerShip player)
            {
                BulletParameters playerBulletParameters = new BulletParameters
                {
                    Position = player.firePoint.position,
                    Direction = player.firePoint.up,
                    Speed =  player.bulletSpeed,
                    Damage = player.bulletDamage,
                    Team = TeamType.Player
                };
                
                return playerBulletParameters;
            }
            
            Vector2 position = ship.firePoint.position;
            Vector2 target = _service.Player.transform.position;
            Vector2 direction = (target - position).normalized;
            
            BulletParameters shipBulletParameters = new BulletParameters
            {
                Position = ship.firePoint.position,
                Direction = direction,
                Speed = ship.bulletSpeed,
                Damage = ship.bulletDamage,
                Team = TeamType.Enemy
            };
            
            return shipBulletParameters;
        }

        void IEnemySpawnedListener.OnEnemySpawned(ShipController enemy)
        {
            AddShip(enemy);
        }

        private void AddShip(ShipController ship)
        {
            ship.OnFire += SpawnBullet;
            _ships.Add(ship);
        }
    }
}