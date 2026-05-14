using Game.Scripts.Services;
using Modules.UI;
using UnityEngine;

namespace Game.Scripts.UI
{
    public class HealthViewPresenter: MonoBehaviour
    {
        [SerializeField] private PlayerService _service;
        [SerializeField] private HealthView _view;

        private void Start()
        {
            _service.Player.OnHealthChanged += UpdateHealth;
        }
        
        private void OnDestroy()
        {
            _service.Player.OnHealthChanged -= UpdateHealth;
        }

        private void UpdateHealth(int hitPoints)
        {
            var maxHitPoints = _service.Player.config.Health;
            _view.SetHealth(hitPoints, maxHitPoints);
        }
    }
}