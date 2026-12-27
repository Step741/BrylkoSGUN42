using UnityEngine;

namespace Game.Shared.Contracts
{
    public interface IUnitView
    {
        Vector3 Position { get; }
        bool IsActive { get; }
        bool IsOnNavMesh { get; }
        bool IsPathPending { get; }
        bool HasPath { get; }

        float RemainingDistance { get; }
        float StoppingDistance { get; }
        float VelocitySqrMagnitude { get; }

        bool SetDestination(Vector3 destination);
        void StopMovement();

        void SetAnimationState(UnitAnimationId state);

        // Kept as a compatibility wrapper for any older view-side callers.
        void SetMovingAnimation(bool isMoving);

        void SetSelected(bool selected);
        void SetSpeed(float speed);
        void ApplySeparation(Vector3 displacement);

        bool TryGetScreenBounds(
            Camera camera,
            out Rect screenBounds);
    }
}
