using Game.Scripts.Services;
using Modules.Utils;
using UnityEngine;

namespace Game.Scripts.UI
{
    public class CameraShakerPresenter: MonoBehaviour
    {
        [SerializeField] private PlayerService _service;
        [SerializeField] private CameraShaker _view;

        private void Start()
        {
            _service.Player.OnHealthChanged += ShakeCamera;
        }

        private void OnDestroy()
        {
            _service.Player.OnHealthChanged -= ShakeCamera;
        }

        private void ShakeCamera(int _)
        {
            _view.Shake();
        }
    }
}