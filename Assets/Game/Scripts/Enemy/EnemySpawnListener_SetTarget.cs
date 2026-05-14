using Game.Scripts.Interfaces;
using Game.Scripts.Services;
using Game.Scripts.ShipBase;
using UnityEngine;

namespace Game.Scripts.Enemy
{
    public class EnemySpawnListener_SetTarget: MonoBehaviour, IEnemySpawnedListener
    {
        [SerializeField] private PlayerService _service;
        public void OnEnemySpawned(ShipController ship)
        {
            var enemy = ship as Enemy;

            enemy.Target = _service.Player;
        }
    }
}