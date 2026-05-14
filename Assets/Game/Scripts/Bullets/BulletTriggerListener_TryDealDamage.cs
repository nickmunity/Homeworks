using Game.Scripts.Interfaces;
using Game.Scripts.Player;
using Game.Scripts.ShipBase;
using UnityEngine;

namespace Game.Scripts.Bullets
{
    public class BulletTriggerListener_TryDealDamage: MonoBehaviour, ITriggeredBulletListener
    {
        public void OnBulletTriggered(BulletData bullet, Collider2D other)
        {
            if (!other.TryGetComponent(out ShipController ship))
                return;

            if (bullet.team == TeamType.Player && ship is Enemy.Enemy ||
                bullet.team == TeamType.Enemy && ship is PlayerShip)
            {
                if (bullet.damage > 0)
                {
                    ship.currentHealth = Mathf.Clamp(ship.currentHealth - bullet.damage, 0, ship.config.Health);
                    ship.NotifyAboutHealthChanged(ship.currentHealth);

                    if (ship.currentHealth <= 0)
                    {
                        ship.NotifyAboutDead();
                        ship.gameObject.SetActive(false);
                    }
                }
            }
        }
    }
}