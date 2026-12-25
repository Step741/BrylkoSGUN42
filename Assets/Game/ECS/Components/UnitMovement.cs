using UnityEngine;

namespace Game.ECS.Components
{
    public struct UnitMovement
    {
        public Vector3 Destination;
        public float Speed;
        public float PathRefreshTimer;
        public bool HasDestination;
    }
}