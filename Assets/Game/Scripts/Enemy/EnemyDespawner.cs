using System.Collections;
using Game.Scripts.Interfaces;
using Game.Scripts.ShipBase;
using UnityEngine;

namespace Game.Scripts.Enemy
{
    public class EnemyDespawner: MonoBehaviour, IEnemyDespawner, IEnemySpawnedListener
    {
        public void Despawn(Enemy enemy)
        {
            StartCoroutine(DespawnInNextFrame(enemy));
        }
        
        private IEnumerator DespawnInNextFrame(Enemy enemy)
        {
            yield return null;
            enemy.gameObject.SetActive(false);
        }

        public void OnEnemySpawned(ShipController ship)
        {
            var enemy = ship as Enemy;
            
            enemy.SetDespawner(this);
        }
    }
}