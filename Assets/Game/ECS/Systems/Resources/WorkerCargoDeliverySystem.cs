using Leopotam.EcsProto;
using UnityEngine;

using Game.ECS.Aspects;
using Game.ECS.Components;
using Game.Shared;
using Game.Shared.Contracts;
using Game.Shared.Services;

namespace Game.ECS.Systems.Resources
{
    public sealed class WorkerCargoDeliverySystem : IProtoInitSystem, IProtoRunSystem
    {
        private GameAspect _aspect;
        private ResourceWorkerSettings _settings;
        private ProtoIt _workers;
        private ProtoIt _bases;

        public void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();
            _aspect = (GameAspect)world.Aspect(typeof(GameAspect));
            _settings = EcsServiceResolver.Get<ResourceWorkerSettings>(systems.Services());

            _workers = new ProtoIt(new[]
            {
                typeof(WorkerCargo),
                typeof(UnitViewId),
                typeof(UnitTeam),
                typeof(UnitHealth),
                typeof(UnitViewLink)
            });
            _workers.Init(world);

            _bases = new ProtoIt(new[]
            {
                typeof(ResourceBaseStorage),
                typeof(ResourceBaseViewLink)
            });
            _bases.Init(world);
        }

        public void Run()
        {
            float deliveryDistanceSqr =
                _settings.InteractionDistance * _settings.InteractionDistance;

            foreach (ProtoEntity worker in _workers)
            {
                if (_aspect.UnitViewIdPool.Get(worker).Value != UnitViewIds.Worker ||
                    _aspect.UnitTeamPool.Get(worker).Value != UnitTeamId.Player ||
                    _aspect.UnitHealthPool.Get(worker).IsDead ||
                    _aspect.UnitDeathStatePool.Has(worker))
                {
                    continue;
                }

                ref WorkerCargo cargo =
                    ref _aspect.WorkerCargoPool.Get(worker);
                if (cargo.TotalAmount <= 0)
                    continue;

                IUnitView unitView =
                    _aspect.UnitViewLinkPool.Get(worker).View;
                if (IsMissingView(unitView) || !unitView.IsActive)
                    continue;

                foreach (ProtoEntity baseEntity in _bases)
                {
                    IResourceBaseView baseView =
                        _aspect.ResourceBaseViewLinkPool.Get(baseEntity).View;
                    if (IsMissingBase(baseView) || !baseView.IsActive)
                        continue;

                    Vector3 offset = unitView.Position - baseView.DropOffPosition;
                    offset.y = 0f;
                    if (offset.sqrMagnitude > deliveryDistanceSqr)
                        continue;

                    ref ResourceBaseStorage storage =
                        ref _aspect.ResourceBaseStoragePool.Get(baseEntity);
                    storage.Add(ResourceKind.Wood, cargo.Wood);
                    storage.Add(ResourceKind.Stone, cargo.Stone);
                    storage.Add(ResourceKind.Food, cargo.Food);
                    cargo.Clear();
                    break;
                }
            }
        }

        private static bool IsMissingView(IUnitView view)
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
