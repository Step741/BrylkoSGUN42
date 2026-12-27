using System.Collections.Generic;
using Leopotam.EcsProto;

using Game.ECS.Aspects;
using Game.ECS.Components;
using Game.Shared.Contracts;
using Game.Shared.Services;

namespace Game.ECS.Systems.Patrol
{
    public sealed class UnitPatrolOrderSystem : IProtoInitSystem, IProtoRunSystem
    {
        private GameAspect _aspect;
        private UnitPatrolCommandService _commands;
        private UnitPatrolRoute _route;
        private ProtoIt _selectedUnits;
        private readonly List<ProtoEntity> _selectedEntities = new List<ProtoEntity>();

        public void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();
            _aspect = (GameAspect)world.Aspect(typeof(GameAspect));

            var services = systems.Services();
            _commands = EcsServiceResolver.Get<UnitPatrolCommandService>(services);
            _route = EcsServiceResolver.Get<UnitPatrolRoute>(services);

            _selectedUnits = new ProtoIt(new[]
            {
                typeof(Selected),
                typeof(UnitTeam),
                typeof(UnitHealth),
                typeof(UnitMovement),
                typeof(UnitViewLink),
                typeof(UnitAnimationState)
            });
            _selectedUnits.Init(world);
        }

        public void Run()
        {
            bool cancelRequested = _commands.ConsumeCancelSelected();
            bool patrolRequested = _commands.ConsumePatrol();

            if (cancelRequested)
            {
                CancelSelectedPatrols();
                return;
            }

            if (!patrolRequested || !_route.IsValid)
                return;

            AssignPatrolToSelected();
        }

        private void AssignPatrolToSelected()
        {
            _selectedEntities.Clear();

            foreach (ProtoEntity entity in _selectedUnits)
                _selectedEntities.Add(entity);

            foreach (ProtoEntity entity in _selectedEntities)
            {
                if (_aspect.UnitTeamPool.Get(entity).Value != UnitTeamId.Player ||
                    _aspect.UnitHealthPool.Get(entity).IsDead ||
                    _aspect.UnitDeathStatePool.Has(entity))
                    continue;

                IUnitView view = _aspect.UnitViewLinkPool.Get(entity).View;
                if (IsMissingView(view) || !view.IsActive)
                    continue;

                ClearOrders(entity);

                if (!_aspect.UnitPatrolProgressPool.Has(entity))
                    _aspect.UnitPatrolProgressPool.Add(entity);

                ref UnitPatrolProgress progress =
                    ref _aspect.UnitPatrolProgressPool.Get(entity);
                progress.CurrentPointIndex = 0;
                progress.HasActivePoint = false;
            }
        }

        private void CancelSelectedPatrols()
        {
            _selectedEntities.Clear();

            foreach (ProtoEntity entity in _selectedUnits)
            {
                if (_aspect.UnitPatrolProgressPool.Has(entity))
                    _selectedEntities.Add(entity);
            }

            foreach (ProtoEntity entity in _selectedEntities)
            {
                _aspect.UnitPatrolProgressPool.Del(entity);

                ref UnitMovement movement =
                    ref _aspect.UnitMovementPool.Get(entity);
                movement.HasDestination = false;
                movement.PathRefreshTimer = 0f;

                IUnitView view = _aspect.UnitViewLinkPool.Get(entity).View;
                if (!IsMissingView(view))
                    view.StopMovement();

                _aspect.UnitAnimationStatePool.Get(entity).Current =
                    UnitAnimationId.Idle;
            }
        }

        private void ClearOrders(ProtoEntity entity)
        {
            if (_aspect.UnitCombatTargetPool.Has(entity))
                _aspect.UnitCombatTargetPool.Del(entity);
            if (_aspect.UnitManualMoveOrderPool.Has(entity))
                _aspect.UnitManualMoveOrderPool.Del(entity);

            if (_aspect.WorkerResourceOrderPool.Has(entity))
                _aspect.WorkerResourceOrderPool.Del(entity);
            if (_aspect.WorkerMovingToSourcePool.Has(entity))
                _aspect.WorkerMovingToSourcePool.Del(entity);
            if (_aspect.WorkerGatheringPool.Has(entity))
                _aspect.WorkerGatheringPool.Del(entity);
            if (_aspect.WorkerMovingToBasePool.Has(entity))
                _aspect.WorkerMovingToBasePool.Del(entity);
            if (_aspect.WorkerReturningToSourcePool.Has(entity))
                _aspect.WorkerReturningToSourcePool.Del(entity);
            if (_aspect.WorkerResourceArrivalEventPool.Has(entity))
                _aspect.WorkerResourceArrivalEventPool.Del(entity);

            ref UnitMovement movement =
                ref _aspect.UnitMovementPool.Get(entity);
            movement.HasDestination = false;
            movement.PathRefreshTimer = 0f;

            IUnitView view = _aspect.UnitViewLinkPool.Get(entity).View;
            if (!IsMissingView(view))
                view.StopMovement();

            _aspect.UnitAnimationStatePool.Get(entity).Current =
                UnitAnimationId.Idle;
        }

        private static bool IsMissingView(IUnitView view)
        {
            if (ReferenceEquals(view, null))
                return true;

            return view is UnityEngine.Object unityObject && unityObject == null;
        }
    }
}
