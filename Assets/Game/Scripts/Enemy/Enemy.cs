using Game.Scripts.Interfaces;
using Game.Scripts.ShipBase;
using UnityEngine;

namespace Game.Scripts.Enemy
{
    // +
    public sealed class Enemy : ShipController
    {
        [Header("Enemy")]
        public ShipController Target;
        public Vector2 Destination;

        [SerializeField]
        private float _fireCooldown = 1.25f;

        [SerializeField]
        private float _stoppingDistance = 0.25f;

        private float _fireTime;

        private IEnemyDespawner _despawner;

        public void SetDespawner(IEnemyDespawner despawner) => _despawner = despawner;

        private void OnEnable() => OnDead += OnCharacterDead;

        private void OnDisable() => OnDead -= OnCharacterDead;

        private void OnCharacterDead() => _despawner.Despawn(this);

        protected override void FixedUpdate()
        {
            base.FixedUpdate();

            if (currentHealth <= 0 || Target == null || Target.currentHealth <= 0)
                return;

            Vector2 distance = Destination - (Vector2) transform.position;
            bool isNotReached = distance.sqrMagnitude > Mathf.Sqrt(_stoppingDistance);
            
            moveDirection = isNotReached ? distance.normalized : Vector3.zero;

            if (isNotReached)
            {
                _motor.MoveStep(distance.normalized);
            }
            else
            {
                float time = Time.time;
                if (time - _fireTime >= _fireCooldown)
                {
                    Fire();
                    _fireTime = time;
                }
            }
        }
    }
}