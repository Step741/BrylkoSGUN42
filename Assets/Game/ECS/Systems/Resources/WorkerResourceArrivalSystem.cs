using Leopotam.EcsProto;
using UnityEngine;

using Game.ECS.Aspects;
using Game.ECS.Components;
using Game.Shared.Contracts;
using Game.Shared.Services;

namespace Game.ECS.Systems.Resources
{
    public sealed class WorkerResourceArrivalSystem : IProtoInitSystem, IProtoRunSystem
    {
        private GameAspect _aspect;
        private ResourceWorkerSettings _settings;
        private ProtoIt _workers;

        public void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();
            _aspect = (GameAspect)world.Aspect(typeof(GameAspect));
            _settings = EcsServiceResolver.Get<ResourceWorkerSettings>(systems.Services());

            _workers = new ProtoIt(new[]
            {
                typeof(WorkerResourceOrder),
                typeof(UnitMovement),
                typeof(UnitViewLink),
                typeof(UnitHealth)
            });
            _workers.Init(world);
        }

        public void Run()
        {
            foreach (ProtoEntity worker in _workers)
            {
                if (_aspect.UnitHealthPool.Get(worker).IsDead ||
                    _aspect.UnitDeathStatePool.Has(worker) ||
                    _aspect.WorkerResourceArrivalEventPool.Has(worker))
                {
                    continue;
                }

                bool movingToSource = _aspect.WorkerMovingToSourcePool.Has(worker);
                bool returningToSource = _aspect.WorkerReturningToSourcePool.Has(worker);
                bool movingToBase = _aspect.WorkerMovingToBasePool.Has(worker);

                if (!movingToSource && !returningToSource && !movingToBase)
                    continue;

                ref UnitMovement movement = ref _aspect.UnitMovementPool.Get(worker);
                if (movement.HasDestination)
                    continue;

                IUnitView unitView = _aspect.UnitViewLinkPool.Get(worker).View;
                if (WorkerResourceNavigation.IsMissingView(unitView) ||
                    !unitView.IsOnNavMesh || unitView.IsPathPending)
                {
                    continue;
                }

                WorkerResourceOrder order = _aspect.WorkerResourceOrderPool.Get(worker);
                Vector3 targetPosition;

                if (movingToBase)
                {
                    if (!_aspect.ResourceBaseViewLinkPool.Has(order.BaseEntity))
                        continue;

                    IResourceBaseView baseView =
                        _aspect.ResourceBaseViewLinkPool.Get(order.BaseEntity).View;
                    if (IsMissingBase(baseView) || !baseView.IsActive)
                        continue;

                    targetPosition = movement.Destination;
                }
                else
                {
                    if (!_aspect.ResourceSourceViewLinkPool.Has(order.SourceEntity))
                        continue;

                    IResourceSourceView sourceView =
                        _aspect.ResourceSourceViewLinkPool.Get(order.SourceEntity).View;
                    if (IsMissingSource(sourceView) || !sourceView.IsActive)
                        continue;

                    targetPosition = sourceView.Position;
                }

                Vector3 offset = unitView.Position - targetPosition;
                offset.y = 0f;
                float arrivalDistance = movingToBase
                    ? 0.75f
                    : _settings.InteractionDistance + 0.5f;
                float maxDistance = arrivalDistance + unitView.StoppingDistance;

                if (offset.sqrMagnitude <= maxDistance * maxDistance)
                    _aspect.WorkerResourceArrivalEventPool.Add(worker);
            }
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
