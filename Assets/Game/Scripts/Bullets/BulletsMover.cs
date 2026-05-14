using System;
using System.Collections.Generic;
using Modules.Utils;
using UnityEngine;

namespace Game.Scripts.Bullets
{
    // +
    public sealed class BulletsMover : MonoBehaviour
    {
        public event Action<BulletData> OnBulletUnderBound;
        [SerializeField]
        private TransformBounds _levelBounds;
        
        private readonly List<BulletData> _bullets = new();

        private void OnDestroy()
        {
            _bullets.Clear();
        }

        private void FixedUpdate()
        {
            for (int i = _bullets.Count - 1; i >= 0; i--)
            {
                var bullet = _bullets[i];
                MoveBullet(bullet);

                if (IsUnderBounds(bullet))
                {
                    OnBulletUnderBound?.Invoke(bullet);
                }
            }
        }

        private void MoveBullet(BulletData bullet)
        {
            Vector3 moveStep = bullet.direction * bullet.speed * Time.fixedDeltaTime;
            bullet.transform.position += moveStep;
        }
        
        private bool IsUnderBounds(BulletData bullet)
        {
            if (!_levelBounds.InBounds(bullet.transform.position))
            {
                _bullets.Remove(bullet);
                bullet.gameObject.SetActive(false);
                
                return true;
            }

            return false;
        }
        
        public void AddToMoveList(BulletData bullet)
        {
            bullet.gameObject.SetActive(true);
            _bullets.Add(bullet);
        }

        public void RemoveFromMoveList(BulletData bullet)
        {
            _bullets.Remove(bullet);
        }
    }
}