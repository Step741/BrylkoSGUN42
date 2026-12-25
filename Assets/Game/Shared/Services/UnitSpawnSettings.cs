using UnityEngine;

namespace Game.Shared.Services
{
    public sealed class UnitSpawnSettings
    {
        public Transform SpawnPoint { get; }
        public float SpawnRadius { get; }
        public float SampleDistance { get; }
        public float DefaultSpeed { get; }

        public UnitSpawnSettings(
            Transform spawnPoint,
            float spawnRadius,
            float sampleDistance,
            float defaultSpeed)
        {
            SpawnPoint = spawnPoint;
            SpawnRadius = spawnRadius;
            SampleDistance = sampleDistance;
            DefaultSpeed = defaultSpeed;
        }
    }
}
