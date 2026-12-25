using UnityEngine;

namespace Game.Shared.Services
{
    public sealed class UnitPathSettings
    {
        public float RefreshInterval { get; }
        public float ArrivalTolerance { get; }
        public float StoppedVelocitySqr { get; }

        public UnitPathSettings(
            float refreshInterval,
            float arrivalTolerance,
            float stoppedVelocitySqr)
        {
            RefreshInterval = Mathf.Max(0.1f, refreshInterval);
            ArrivalTolerance = Mathf.Max(0f, arrivalTolerance);
            StoppedVelocitySqr = Mathf.Max(0f, stoppedVelocitySqr);
        }
    }
}
