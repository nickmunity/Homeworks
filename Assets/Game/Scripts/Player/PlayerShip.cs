using Game.Scripts.ShipBase;
using Modules.Utils;
using UnityEngine;

namespace Game.Scripts.Player
{
    // +
    public sealed class PlayerShip : ShipController
    {
        [SerializeField]
        private TransformBounds _playerArea;

        public void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
                Fire();

            float dx = Input.GetAxisRaw("Horizontal");
            float dy = Input.GetAxisRaw("Vertical");
            moveDirection = new Vector2(dx, dy);

            if (currentHealth > 0)
            {
                _motor.MoveStep(moveDirection);
            }
        }

        protected override void LateUpdate()
        {
            base.LateUpdate();
            transform.position = _playerArea.ClampInBounds(transform.position);
        }
    }
}