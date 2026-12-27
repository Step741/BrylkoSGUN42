using Leopotam.EcsProto;
using UnityEngine;

using Game.Shared;
using Game.ECS.Aspects;
using Game.ECS.Components;
using Game.Shared.Contracts;
using Game.Shared.Services;

namespace Game.ECS.Systems.Resources
{
    public sealed class WorkerResourceOrderSystem : IProtoInitSystem, IProtoRunSystem
    {
        private GameAspect _aspect;
        private ResourceGatherCommandService _commands;
        private ResourceWorkerSettings _settings;
        private ProtoIt _selectedWorkers;
        private ProtoIt _sources;
        private ProtoIt _bases;

        public void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();
            _aspect = (GameAspect)world.Aspect(typeof(GameAspect));

            var services = systems.Services();
            _commands = EcsServiceResolver.Get<ResourceGatherCommandService>(services);
            _settings = EcsServiceResolver.Get<ResourceWorkerSettings>(services);

            _selectedWorkers = new ProtoIt(new[]
            {
                typeof(Selected),
                typeof(UnitViewId),
                typeof(UnitTeam),
                typeof(UnitHealth),
                typeof(UnitMovement),
                typeof(UnitViewLink),
                typeof(UnitAnimationState)
            });
            _selectedWorkers.Init(world);

            _sources = new ProtoIt(new[]
            {
                typeof(ResourceSource),
                typeof(ResourceSourceViewLink)
            });
            _sources.Init(world);

            _bases = new ProtoIt(new[]
            {
                typeof(ResourceBaseStorage),
                typeof(ResourceBaseViewLink)
            });
            _bases.Init(world);
        }

        public void Run()
        {
            if (_commands.ConsumeCancelSelected())
                CancelSelectedOrders();

            while (_commands.TryDequeueGather(out IResourceSourceView requestedSource))
                AssignGatherOrder(requestedSource);
        }

        private void AssignGatherOrder(IResourceSourceView requestedSource)
        {
            if (IsMissingSource(requestedSource) || !requestedSource.IsActive)
                return;

            if (!TryFindSource(requestedSource, out ProtoEntity sourceEntity))
                return;

            if (_aspect.ResourceSourcePool.Get(sourceEntity).IsDepleted)
                return;

            if (!TryFindBase(out ProtoEntity baseEntity))
                return;

            foreach (ProtoEntity worker in _selectedWorkers)
            {
                if (_aspect.UnitTeamPool.Get(worker).Value != UnitTeamId.Player ||
                    _aspect.UnitViewIdPool.Get(worker).Value != UnitViewIds.Worker ||
                    _aspect.UnitHealthPool.Get(worker).IsDead ||
                    _aspect.UnitDeathStatePool.Has(worker))
                {
                    continue;
                }

                IUnitView view = _aspect.UnitViewLinkPool.Get(worker).View;
                if (WorkerResourceNavigation.IsMissingView(view) || !view.IsActive)
                    continue;

                ref UnitMovement movement = ref _aspect.UnitMovementPool.Get(worker);
                ref UnitAnimationState animation =
                    ref _aspect.UnitAnimationStatePool.Get(worker);

                if (!_aspect.WorkerCargoPool.Has(worker))
                    _aspect.WorkerCargoPool.Add(worker);

                WorkerCargo cargo = _aspect.WorkerCargoPool.Get(worker);
                bool deliverCargoFirst = cargo.TotalAmount >= _settings.CarryCapacity;
                Vector3 destination = requestedSource.Position;
                bool useInteractionOffset = true;

                if (deliverCargoFirst)
                {
                    IResourceBaseView baseView =
                        _aspect.ResourceBaseViewLinkPool.Get(baseEntity).View;
                    if (IsMissingBase(baseView) || !baseView.IsActive)
                        continue;

                    destination = baseView.DropOffPosition;
                    useInteractionOffset = false;
                }

                if (!WorkerResourceNavigation.TrySetDestination(
                    view,
                    ref movement,
                    ref animation,
                    destination,
                    _settings,
                    useInteractionOffset))
                {
                    continue;
                }

                if (_aspect.UnitCombatTargetPool.Has(worker))
                    _aspect.UnitCombatTargetPool.Del(worker);
                if (_aspect.UnitManualMoveOrderPool.Has(worker))
                    _aspect.UnitManualMoveOrderPool.Del(worker);

                WorkerResourceNavigation.ClearStages(_aspect, worker);

                if (!_aspect.WorkerResourceOrderPool.Has(worker))
                    _aspect.WorkerResourceOrderPool.Add(worker);

                ref WorkerResourceOrder order =
                    ref _aspect.WorkerResourceOrderPool.Get(worker);
                order.SourceEntity = sourceEntity;
                order.BaseEntity = baseEntity;

                if (deliverCargoFirst)
                    _aspect.WorkerMovingToBasePool.Add(worker);
                else
                    _aspect.WorkerMovingToSourcePool.Add(worker);
            }
        }

        private void CancelSelectedOrders()
        {
            foreach (ProtoEntity worker in _selectedWorkers)
            {
                if (!_aspect.WorkerResourceOrderPool.Has(worker))
                    continue;

                WorkerResourceNavigation.ClearOrder(_aspect, worker);

                ref UnitMovement movement = ref _aspect.UnitMovementPool.Get(worker);
                movement.HasDestination = false;
                movement.PathRefreshTimer = 0f;

                IUnitView view = _aspect.UnitViewLinkPool.Get(worker).View;
                if (!WorkerResourceNavigation.IsMissingView(view))
                    view.StopMovement();

                _aspect.UnitAnimationStatePool.Get(worker).Current =
                    UnitAnimationId.Idle;
            }
        }

        private bool TryFindSource(
            IResourceSourceView requestedSource,
            out ProtoEntity sourceEntity)
        {
            sourceEntity = default;

            foreach (ProtoEntity entity in _sources)
            {
                IResourceSourceView view =
                    _aspect.ResourceSourceViewLinkPool.Get(entity).View;

                if (!ReferenceEquals(view, requestedSource))
                    continue;

                sourceEntity = entity;
                return true;
            }

            return false;
        }

        private bool TryFindBase(out ProtoEntity baseEntity)
        {
            baseEntity = default;

            foreach (ProtoEntity entity in _bases)
            {
                IResourceBaseView view =
                    _aspect.ResourceBaseViewLinkPool.Get(entity).View;

                if (IsMissingBase(view) || !view.IsActive)
                    continue;

                baseEntity = entity;
                return true;
            }

            return false;
        }

        private static bool IsMissingSource(IResourceSourceView view)
        {
            if (ReferenceEquals(view, null))
                return true;

            return view is UnityEngine.Object unityObject && unityObject == null;
        }

        private static bool IsMissingBase(IResourceBaseView view)
        {
            if (ReferenceEquals(view, null))
                return true;

            return view is UnityEngine.Object unityObject && unityObject == null;
        }
    }
}
