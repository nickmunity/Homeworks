using Game.Scripts.Interfaces;
using Game.Scripts.ShipBase;
using Modules.UI;
using UnityEngine;

namespace Game.Scripts.UI
{
    public class ScoreViewPresenter: MonoBehaviour, IEnemyDiedListener
    {
        [SerializeField] private ScoreView _scoreView;
        private int _destroyedEnemies;

        private void Start()
        {
            _scoreView.SetValue(_destroyedEnemies);
        }

        public void OnEnemyDied(ShipController enemy)
        {
            _destroyedEnemies++;
            _scoreView.SetValue(_destroyedEnemies);
        }
    }
}