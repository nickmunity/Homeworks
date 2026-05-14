using Game.Scripts.Services;
using Modules.UI;
using UnityEngine;

namespace Game.Scripts.UI
{
    public class GameOverScreenPresenter: MonoBehaviour
    {
        [SerializeField] private PlayerService _service;
        [SerializeField] private GameOverView _view;

        private void Start()
        {
            _service.Player.OnDead += ShowGameOverScreen;
        }

        private void OnDestroy()
        {
            _service.Player.OnDead -= ShowGameOverScreen;
        }

        private void ShowGameOverScreen()
        {
            _view.Show();
        }
    }
}