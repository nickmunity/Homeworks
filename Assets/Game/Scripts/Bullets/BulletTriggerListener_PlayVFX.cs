using Game.Scripts.Configs;
using Game.Scripts.Interfaces;
using UnityEngine;

namespace Game.Scripts.Bullets
{
    public class BulletTriggerListener_PlayVFX: MonoBehaviour, ITriggeredBulletListener
    {
        [SerializeField]
        private BulletViewConfig _config;
        
        void ITriggeredBulletListener.OnBulletTriggered(BulletData bullet, Collider2D other)
        {
            GameObject prefab = _config.ExplosionVFX;
            Instantiate(prefab, bullet.transform.position, prefab.transform.rotation);
        }
    }
}