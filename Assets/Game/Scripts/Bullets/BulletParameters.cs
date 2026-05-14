

using Game.Scripts.ShipBase;
using UnityEngine;

namespace Game.Scripts.Bullets
{
    public struct BulletParameters
    {
        public Vector2 Position;
        public Vector2 Direction;
        public float Speed;
        public int Damage;
        public TeamType Team;
    }
}