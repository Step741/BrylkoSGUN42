using UnityEngine;
using UnityEngine.AI;
using Leopotam.EcsProto;

using Game.ECS.Aspects;
using Game.ECS.Components;
using Game.Shared.Contracts;
using Game.Shared.Services;

namespace Game.ECS.Systems.Patrol
{
    public sealed class UnitPatrolMovementSystem : IProtoInitSystem, IProtoRunSystem
    {
        private GameAspect _aspect;
        private UnitPatrolRoute _route;
        private UnitPathSettings _pathSettings;
        private ProtoIt _patrollingUnits;

        public void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();
            _aspect = (GameAspect)world.Aspect(typeof(GameAspect));

            var services = systems.Services();
            _route = EcsServiceResolver.Get<UnitPatrolRoute>(services);
            _pathSettings = EcsServiceResolver.Get<UnitPathSettings>(services);

            _patrollingUnits = new ProtoIt(new[]
            {
                typeof(UnitPatrolProgress),
                typeof(UnitTeam),
                typeof(UnitHealth),
                typeof(UnitMovement),
                typeof(UnitViewLink),
                typeof(UnitAnimationState)
            });
            _patrollingUnits.Init(world);
        }

        public void Run()
        {
            if (!_route.IsValid)
                return;

            foreach (ProtoEntity entity in _patrollingUnits)
            {
                if (_aspect.UnitTeamPool.Get(entity).Value != UnitTeamId.Player ||
                    _aspect.UnitHealthPool.Get(entity).IsDead ||
                    _aspect.UnitDeathStatePool.Has(entity))
                    continue;

                ref UnitMovement movement =
                    ref _aspect.UnitMovementPool.Get(entity);
                if (movement.HasDestination)
                    continue;

                IUnitView view = _aspect.UnitViewLinkPool.Get(entity).View;
                if (IsMissingView(view) || !view.IsActive || !view.IsOnNavMesh)
                    continue;

                ref UnitPatrolProgress progress =
                    ref _aspect.UnitPatrolProgressPool.Get(entity);

                if (progress.HasActivePoint)
                {
                    progress.CurrentPointIndex =
                        (progress.CurrentPointIndex + 1) % _route.Count;
                    progress.HasActivePoint = false;
                }

                Vector3 requestedPoint =
                    _route.GetPoint(progress.CurrentPointIndex);

                if (!NavMesh.SamplePosition(
                    requestedPoint,
                    out NavMeshHit hit,
                    _route.SampleDistance,
                    NavMesh.AllAreas))
                    continue;

                view.SetSpeed(movement.Speed);
                if (!view.SetDestination(hit.position))
                    continue;

                movement.Destination = hit.position;
                movement.HasDestination = true;
                movement.PathRefreshTimer = _pathSettings.RefreshInterval;
                progress.HasActivePoint = true;

                _aspect.UnitAnimationStatePool.Get(entity).Current =
                    UnitAnimationId.Run;
            }
        }

        private static bool IsMissingView(IUnitView view)
        {
            if (ReferenceEquals(view, null))
                return true;

            return view is UnityEngine.Object unityObject && unityObject == null;
        }
    }
}
