using System;

namespace Game.Shared.Services
{
    public sealed class ResourceWorkerSettings
    {
        public float GatherInterval { get; }
        public int GatherAmount { get; }
        public int CarryCapacity { get; }
        public float InteractionDistance { get; }
        public float NavMeshSampleDistance { get; }

        public ResourceWorkerSettings(
            float gatherInterval,
            int gatherAmount,
            int carryCapacity,
            float interactionDistance,
            float navMeshSampleDistance)
        {
            GatherInterval = Math.Max(0.05f, gatherInterval);
            GatherAmount = Math.Max(1, gatherAmount);
            CarryCapacity = Math.Max(1, carryCapacity);
            InteractionDistance = Math.Max(0.1f, interactionDistance);
            NavMeshSampleDistance = Math.Max(0.1f, navMeshSampleDistance);
        }
    }
}
