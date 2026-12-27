using System.Collections.Generic;
using Leopotam.EcsProto;

using Game.ECS.Components;
using Game.Shared;
using Game.Shared.Contracts;

namespace Game.ECS.Systems.UI
{
    public sealed class UnitHudSystem : IProtoInitSystem, IProtoRunSystem
    {
        private IUnitHudPresenter _presenter;
        private IUnitViewPool _viewPool;
        private ProtoIt _selectedUnits;

        public void Init(IProtoSystems systems)
        {
            Dictionary<System.Type, object> services = systems.Services();
            _presenter = EcsServiceResolver.Get<IUnitHudPresenter>(services);
            _viewPool = EcsServiceResolver.Get<IUnitViewPool>(services);

            _selectedUnits = new ProtoIt(new[] { typeof(Selected) });
            _selectedUnits.Init(systems.World());
        }

        public void Run()
        {
            int selectedCount = 0;
            foreach (ProtoEntity entity in _selectedUnits)
                selectedCount++;

            _presenter?.PresentSelectedCount(selectedCount);
            _presenter?.PresentPoolCounts(
                _viewPool.GetFreeCount(UnitViewIds.Worker),
                _viewPool.GetTotalCount(UnitViewIds.Worker),
                _viewPool.GetFreeCount(UnitViewIds.Soldier),
                _viewPool.GetTotalCount(UnitViewIds.Soldier),
                _viewPool.GetFreeCount(UnitViewIds.Enemy),
                _viewPool.GetTotalCount(UnitViewIds.Enemy));
        }
    }
}
