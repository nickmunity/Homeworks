using Game.Scripts.Player;
using UnityEngine;

namespace Game.Scripts.Services
{
    public class PlayerService: MonoBehaviour
    {
        [SerializeField] private PlayerShip _player;

        public PlayerShip Player => _player;
    }
}