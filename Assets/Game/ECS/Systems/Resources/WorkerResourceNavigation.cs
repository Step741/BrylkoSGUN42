using UnityEngine;
using UnityEngine.AI;

using Game.ECS.Aspects;
using Game.ECS.Components;
using Game.Shared.Contracts;
using Game.Shared.Services;

namespace Game.ECS.Systems.Resources
{
    internal static class WorkerResourceNavigation
    {
        public static bool TrySetDestination(
            IUnitView view,
            ref UnitMovement movement,
            ref UnitAnimationState animation,
            Vector3 targetPosition,
            ResourceWorkerSettings settings,
            bool useInteractionOffset = true)
        {
            if (IsMissingView(view) || !view.IsOnNavMesh)
                return false;

            Vector3 desiredPosition = targetPosition;
            float arrivalDistance = 0.75f;

            if (useInteractionOffset)
            {
                Vector3 offset = view.Position - targetPosition;
                offset.y = 0f;

                if (offset.sqrMagnitude < 0.0001f)
                    offset = Vector3.forward;

                desiredPosition =
                    targetPosition + offset.normalized * settings.InteractionDistance;

                arrivalDistance = settings.InteractionDistance;
            }

            if (HorizontalDistanceSqr(view.Position, targetPosition) <=
                arrivalDistance * arrivalDistance)
            {
                view.StopMovement();
                movement.Destination = desiredPosition;
                movement.HasDestination = false;
                movement.PathRefreshTimer = 0f;
                animation.Current = UnitAnimationId.Idle;
                return true;
            }

            if (!NavMesh.SamplePosition(
                desiredPosition,
                out NavMeshHit hit,
                settings.NavMeshSampleDistance,
                NavMesh.AllAreas))
            {
                return false;
            }

            view.SetSpeed(movement.Speed);
            if (!view.SetDestination(hit.position))
                return false;

            movement.Destination = hit.position;
            movement.PathRefreshTimer = 0f;
            movement.HasDestination = true;
            animation.Current = UnitAnimationId.Run;
            return true;
        }

        public static void ClearStages(GameAspect aspect, Leopotam.EcsProto.ProtoEntity entity)
        {
            if (aspect.WorkerMovingToSourcePool.Has(entity))
                aspect.WorkerMovingToSourcePool.Del(entity);
            if (aspect.WorkerGatheringPool.Has(entity))
                aspect.WorkerGatheringPool.Del(entity);
            if (aspect.WorkerMovingToBasePool.Has(entity))
                aspect.WorkerMovingToBasePool.Del(entity);
            if (aspect.WorkerReturningToSourcePool.Has(entity))
                aspect.WorkerReturningToSourcePool.Del(entity);
            if (aspect.WorkerResourceArrivalEventPool.Has(entity))
                aspect.WorkerResourceArrivalEventPool.Del(entity);
        }

        public static void ClearOrder(GameAspect aspect, Leopotam.EcsProto.ProtoEntity entity)
        {
            ClearStages(aspect, entity);
            if (aspect.WorkerResourceOrderPool.Has(entity))
                aspect.WorkerResourceOrderPool.Del(entity);
        }

        public static bool IsMissingView(IUnitView view)
        {
            if (ReferenceEquals(view, null))
                return true;

            return view is UnityEngine.Object unityObject && unityObject == null;
        }

        public static float HorizontalDistanceSqr(Vector3 first, Vector3 second)
        {
            Vector3 offset = first - second;
            offset.y = 0f;
            return offset.sqrMagnitude;
        }
    }
}
