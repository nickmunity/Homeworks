using System;
using Game.Scripts.Interfaces;
using Game.Scripts.ShipBase;
using UnityEngine;

namespace Game.Scripts.Bullets
{
    public class BulletSpawner: MonoBehaviour, IBulletSpawner
    {
        public event Action<BulletData> OnBulletSpawned;

        [SerializeField] 
        private BulletsPool _pool;
        
        public void Spawn(BulletParameters parameters)
        {
            var direction = parameters.Direction;
            var speed = parameters.Speed;
            var position = parameters.Position;
            var damage = parameters.Damage;
            var team = parameters.Team;
            
            BulletData bullet = _pool.Get();
            bullet.gameObject.SetActive(true);
            
            bullet.direction = direction;
            bullet.speed = speed;
            bullet.damage = damage;
            bullet.team = team;

            bullet.transform.position = position;
            bullet.transform.rotation = Quaternion.LookRotation(direction, Vector3.forward);
            bullet.gameObject.layer = team switch
            {
                TeamType.None => LayerMask.NameToLayer("Default"),
                TeamType.Player => LayerMask.NameToLayer("PlayerBullet"),
                TeamType.Enemy => LayerMask.NameToLayer("EnemyBullet"),
                _ => throw new ArgumentOutOfRangeException(nameof(team), team, null)
            };

            if (team == TeamType.Player)
            {
                bullet.blueVFX.SetActive(true);
                bullet.redVFX.SetActive(false);
            }
            else
            {
                bullet.blueVFX.SetActive(false);
                bullet.redVFX.SetActive(true);
            }
            
            OnBulletSpawned?.Invoke(bullet);
        }
    }
}