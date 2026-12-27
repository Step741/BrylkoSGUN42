using System.Collections.Generic;
using UnityEngine;
using Leopotam.EcsProto;

using Game.ECS.Aspects;
using Game.ECS.Components;
using Game.Shared.Contracts;
using Game.Shared.Services;

namespace Game.ECS.Systems.Units
{
    public sealed class UnitPathRefreshSystem : IProtoInitSystem, IProtoRunSystem
    {
        private GameAspect _aspect;
        private UnitPathSettings _settings;
        private ProtoIt _units;

        public void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();
            _aspect = (GameAspect)world.Aspect(typeof(GameAspect));

            Dictionary<System.Type, object> services = systems.Services();
            _settings = services[typeof(UnitPathSettings)] as UnitPathSettings;

            _units = new ProtoIt(new[]
            {
                typeof(UnitMovement),
                typeof(UnitViewLink),
                typeof(UnitAnimationState)
            });

            _units.Init(world);
        }

        public void Run()
        {
            float deltaTime = Time.deltaTime;

            foreach (ProtoEntity entity in _units)
            {
                ref UnitMovement movement =
                    ref _aspect.UnitMovementPool.Get(entity);

                if (!movement.HasDestination)
                    continue;

                IUnitView view = _aspect.UnitViewLinkPool.Get(entity).View;
                if (IsMissingView(view) || !view.IsOnNavMesh)
                    continue;

                if (view.IsPathPending)
                    continue;

                bool reached =
                    view.RemainingDistance <=
                        view.StoppingDistance + _settings.ArrivalTolerance &&
                    view.VelocitySqrMagnitude <= _settings.StoppedVelocitySqr;

                if (reached)
                {
                    movement.HasDestination = false;
                    if (_aspect.UnitManualMoveOrderPool.Has(entity))
                        _aspect.UnitManualMoveOrderPool.Del(entity);

                    ref UnitAnimationState animation =
                        ref _aspect.UnitAnimationStatePool.Get(entity);
                    animation.Current = UnitAnimationId.Idle;
                    continue;
                }

                movement.PathRefreshTimer -= deltaTime;
                if (movement.PathRefreshTimer > 0f)
                    continue;

                view.SetDestination(movement.Destination);
                movement.PathRefreshTimer = _settings.RefreshInterval;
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
