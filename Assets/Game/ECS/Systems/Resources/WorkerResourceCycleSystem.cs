using System;
using System.Collections.Generic;
using Leopotam.EcsProto;
using UnityEngine;

using Game.ECS.Aspects;
using Game.ECS.Components;
using Game.Shared.Contracts;
using Game.Shared.Services;

namespace Game.ECS.Systems.Resources
{
    public sealed class WorkerResourceCycleSystem : IProtoInitSystem, IProtoRunSystem
    {
        private GameAspect _aspect;
        private ResourceWorkerSettings _settings;
        private ProtoIt _workers;
        private readonly List<ProtoEntity> _workerEntities = new List<ProtoEntity>();

        public void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();
            _aspect = (GameAspect)world.Aspect(typeof(GameAspect));
            _settings = EcsServiceResolver.Get<ResourceWorkerSettings>(systems.Services());

            _workers = new ProtoIt(new[]
            {
                typeof(WorkerResourceOrder),
                typeof(WorkerCargo),
                typeof(UnitMovement),
                typeof(UnitViewLink),
                typeof(UnitHealth),
                typeof(UnitAnimationState)
            });
            _workers.Init(world);
        }

        public void Run()
        {
            _workerEntities.Clear();
            foreach (ProtoEntity worker in _workers)
                _workerEntities.Add(worker);

            float deltaTime = Time.deltaTime;
            for (int i = 0; i < _workerEntities.Count; i++)
            {
                ProtoEntity worker = _workerEntities[i];
                if (!_aspect.WorkerResourceOrderPool.Has(worker) ||
                    _aspect.UnitHealthPool.Get(worker).IsDead ||
                    _aspect.UnitDeathStatePool.Has(worker))
                {
                    continue;
                }

                if (_aspect.WorkerResourceArrivalEventPool.Has(worker))
                {
                    ProcessArrival(worker);
                    if (!_aspect.WorkerResourceOrderPool.Has(worker))
                        continue;
                }

                if (_aspect.WorkerGatheringPool.Has(worker))
                    ProcessGathering(worker, deltaTime);
                else if (!_aspect.WorkerResourceArrivalEventPool.Has(worker))
                    EnsureTravel(worker);
            }
        }

        private void ProcessArrival(ProtoEntity worker)
        {
            _aspect.WorkerResourceArrivalEventPool.Del(worker);

            if (_aspect.WorkerMovingToSourcePool.Has(worker))
            {
                _aspect.WorkerMovingToSourcePool.Del(worker);
                StartGathering(worker);
                return;
            }

            if (_aspect.WorkerReturningToSourcePool.Has(worker))
            {
                _aspect.WorkerReturningToSourcePool.Del(worker);
                StartGathering(worker);
                return;
            }

            if (_aspect.WorkerMovingToBasePool.Has(worker))
            {
                _aspect.WorkerMovingToBasePool.Del(worker);
                DepositResources(worker);
                if (!_aspect.WorkerResourceOrderPool.Has(worker))
                    return;

                WorkerResourceOrder order = _aspect.WorkerResourceOrderPool.Get(worker);
                if (GetSourceRemaining(order.SourceEntity) > 0)
                    StartTravelToSource(worker, true);
                else
                    ClearOrder(worker);
            }
        }

        private void StartGathering(ProtoEntity worker)
        {
            WorkerResourceOrder order = _aspect.WorkerResourceOrderPool.Get(worker);
            WorkerCargo cargo = _aspect.WorkerCargoPool.Get(worker);
            int remaining = GetSourceRemaining(order.SourceEntity);

            if (cargo.TotalAmount >= _settings.CarryCapacity)
            {
                StartTravelToBase(worker);
                return;
            }

            if (remaining <= 0)
            {
                if (cargo.TotalAmount > 0)
                    StartTravelToBase(worker);
                else
                    ClearOrder(worker);
                return;
            }

            WorkerResourceNavigation.ClearStages(_aspect, worker);
            ref WorkerGathering gathering =
                ref _aspect.WorkerGatheringPool.Add(worker);
            gathering.RemainingTime = _settings.GatherInterval;
            StopAndIdle(worker);
        }

        private void ProcessGathering(ProtoEntity worker, float deltaTime)
        {
            ref WorkerResourceOrder order =
                ref _aspect.WorkerResourceOrderPool.Get(worker);
            ref WorkerCargo cargo =
                ref _aspect.WorkerCargoPool.Get(worker);
            int remaining = GetSourceRemaining(order.SourceEntity);

            if (remaining <= 0)
            {
                if (cargo.TotalAmount > 0)
                    StartTravelToBase(worker);
                else
                    ClearOrder(worker);
                return;
            }

            ref WorkerGathering gathering =
                ref _aspect.WorkerGatheringPool.Get(worker);
            gathering.RemainingTime -= deltaTime;
            if (gathering.RemainingTime > 0f)
                return;

            int freeCapacity = _settings.CarryCapacity - cargo.TotalAmount;
            if (freeCapacity <= 0)
            {
                StartTravelToBase(worker);
                return;
            }

            ref ResourceSource source =
                ref _aspect.ResourceSourcePool.Get(order.SourceEntity);
            int amount = Math.Min(
                _settings.GatherAmount,
                Math.Min(freeCapacity, source.RemainingAmount));

            if (amount <= 0)
            {
                if (cargo.TotalAmount > 0)
                    StartTravelToBase(worker);
                else
                    ClearOrder(worker);
                return;
            }

            source.RemainingAmount -= amount;
            cargo.Add(source.Kind, amount);

            if (cargo.TotalAmount >= _settings.CarryCapacity ||
                source.RemainingAmount <= 0)
            {
                StartTravelToBase(worker);
            }
            else
            {
                gathering.RemainingTime = _settings.GatherInterval;
            }
        }

        private void StartTravelToBase(ProtoEntity worker)
        {
            WorkerResourceNavigation.ClearStages(_aspect, worker);
            _aspect.WorkerMovingToBasePool.Add(worker);
            if (!TrySetTravelDestination(worker, true))
                StopAndIdle(worker);
        }

        private void StartTravelToSource(ProtoEntity worker, bool returning)
        {
            WorkerResourceNavigation.ClearStages(_aspect, worker);
            if (returning)
                _aspect.WorkerReturningToSourcePool.Add(worker);
            else
                _aspect.WorkerMovingToSourcePool.Add(worker);

            if (!TrySetTravelDestination(worker, false))
                StopAndIdle(worker);
        }

        private bool TrySetTravelDestination(ProtoEntity worker, bool toBase)
        {
            WorkerResourceOrder order = _aspect.WorkerResourceOrderPool.Get(worker);
            Vector3 targetPosition;

            if (toBase)
            {
                if (!_aspect.ResourceBaseViewLinkPool.Has(order.BaseEntity))
                    return false;

                IResourceBaseView baseView =
                    _aspect.ResourceBaseViewLinkPool.Get(order.BaseEntity).View;
                if (IsMissingBase(baseView) || !baseView.IsActive)
                    return false;

                targetPosition = baseView.DropOffPosition;
            }
            else
            {
                if (!_aspect.ResourceSourceViewLinkPool.Has(order.SourceEntity))
                    return false;

                IResourceSourceView sourceView =
                    _aspect.ResourceSourceViewLinkPool.Get(order.SourceEntity).View;
                if (IsMissingSource(sourceView) || !sourceView.IsActive)
                    return false;

                targetPosition = sourceView.Position;
            }

            IUnitView view = _aspect.UnitViewLinkPool.Get(worker).View;
            ref UnitMovement movement = ref _aspect.UnitMovementPool.Get(worker);
            ref UnitAnimationState animation =
                ref _aspect.UnitAnimationStatePool.Get(worker);

            return WorkerResourceNavigation.TrySetDestination(
                view,
                ref movement,
                ref animation,
                targetPosition,
                _settings,
                !toBase);
        }

        private void EnsureTravel(ProtoEntity worker)
        {
            ref UnitMovement movement = ref _aspect.UnitMovementPool.Get(worker);
            if (movement.HasDestination)
                return;

            bool toBase = _aspect.WorkerMovingToBasePool.Has(worker);
            bool toSource = _aspect.WorkerMovingToSourcePool.Has(worker) ||
                            _aspect.WorkerReturningToSourcePool.Has(worker);
            if (!toBase && !toSource)
                return;

            TrySetTravelDestination(worker, toBase);
        }

        private void DepositResources(ProtoEntity worker)
        {
            WorkerResourceOrder order =
                _aspect.WorkerResourceOrderPool.Get(worker);

            if (!_aspect.ResourceBaseStoragePool.Has(order.BaseEntity))
                return;

            ref WorkerCargo cargo =
                ref _aspect.WorkerCargoPool.Get(worker);
            if (cargo.TotalAmount <= 0)
                return;

            ref ResourceBaseStorage storage =
                ref _aspect.ResourceBaseStoragePool.Get(order.BaseEntity);
            storage.Add(ResourceKind.Wood, cargo.Wood);
            storage.Add(ResourceKind.Stone, cargo.Stone);
            storage.Add(ResourceKind.Food, cargo.Food);
            cargo.Clear();
        }

        private int GetSourceRemaining(ProtoEntity sourceEntity)
        {
            if (!_aspect.ResourceSourcePool.Has(sourceEntity))
                return 0;

            return _aspect.ResourceSourcePool.Get(sourceEntity).RemainingAmount;
        }

        private void ClearOrder(ProtoEntity worker)
        {
            WorkerResourceNavigation.ClearOrder(_aspect, worker);

            ref UnitMovement movement = ref _aspect.UnitMovementPool.Get(worker);
            movement.HasDestination = false;
            movement.PathRefreshTimer = 0f;
            StopAndIdle(worker);
        }

        private void StopAndIdle(ProtoEntity worker)
        {
            ref UnitMovement movement = ref _aspect.UnitMovementPool.Get(worker);
            movement.HasDestination = false;
            movement.PathRefreshTimer = 0f;

            IUnitView view = _aspect.UnitViewLinkPool.Get(worker).View;
            if (!WorkerResourceNavigation.IsMissingView(view))
                view.StopMovement();

            _aspect.UnitAnimationStatePool.Get(worker).Current = UnitAnimationId.Idle;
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
