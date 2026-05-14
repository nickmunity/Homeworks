using Game.Scripts.Enemy;
using Game.Scripts.Services;
using UnityEngine;

namespace Game.Scripts.Player
{
    public class GameOverListener_StopSpawn: MonoBehaviour
    {
        [SerializeField] private PlayerService _service;
        [SerializeField] private EnemyFactory _factory;

        private void Start()
        {
            _service.Player.OnDead += OnGameOver;
        }

        private void OnDestroy()
        {
            _service.Player.OnDead -= OnGameOver;
        }

        private void OnGameOver()
        {
            _factory.CanSpawn = false;
        }
    }
}