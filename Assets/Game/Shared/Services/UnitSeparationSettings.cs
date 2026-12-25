using UnityEngine;

namespace Game.Shared.Services
{
    public sealed class UnitSeparationSettings
    {
        public float Radius { get; }
        public float Strength { get; }
        public float MaxSpeed { get; }

        public UnitSeparationSettings(float radius, float strength, float maxSpeed)
        {
            Radius = Mathf.Max(0.1f, radius);
            Strength = Mathf.Max(0f, strength);
            MaxSpeed = Mathf.Max(0f, maxSpeed);
        }
    }
}
