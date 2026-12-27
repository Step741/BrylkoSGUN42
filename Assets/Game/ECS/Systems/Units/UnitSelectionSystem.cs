using System.Collections.Generic;
using Leopotam.EcsProto;

using Game.ECS.Aspects;
using Game.ECS.Components;
using Game.Shared.Contracts;
using Game.Shared.Services;

namespace Game.ECS.Systems.Units
{
    public sealed class UnitSelectionSystem : IProtoInitSystem, IProtoRunSystem
    {
        private GameAspect _aspect;
        private UnitSelectionCommandService _commands;
        private ProtoIt _selectedUnits;
        private ProtoIt _activeUnits;

        private readonly List<IUnitView> _requestedViews = new List<IUnitView>();
        private readonly List<ProtoEntity> _selectedEntities = new List<ProtoEntity>();
        private readonly List<ProtoEntity> _activeEntities = new List<ProtoEntity>();

        public void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();
            _aspect = (GameAspect)world.Aspect(typeof(GameAspect));
            Dictionary<System.Type, object> services = systems.Services();
            _commands = EcsServiceResolver.Get<UnitSelectionCommandService>(services);

            _selectedUnits = new ProtoIt(new[] { typeof(Selected) });
            _selectedUnits.Init(world);

            _activeUnits = new ProtoIt(new[]
            {
                typeof(UnitTeam),
                typeof(UnitViewId),
                typeof(UnitViewLink)
            });
            _activeUnits.Init(world);
        }

        public void Run()
        {
            if (!_commands.TryConsume(_requestedViews))
                return;

            _activeEntities.Clear();
            foreach (ProtoEntity entity in _activeUnits)
                _activeEntities.Add(entity);

            // Clicking an enemy must not clear the player's current selection.
            // An empty request (clicking the ground) still clears it.
            if (_requestedViews.Count > 0 && !ContainsPlayerViewRequest())
            {
                _requestedViews.Clear();
                return;
            }

            ClearSelection();

            for (int requestedIndex = 0; requestedIndex < _requestedViews.Count; requestedIndex++)
            {
                IUnitView requestedView = _requestedViews[requestedIndex];
                if (requestedView == null)
                    continue;

                for (int entityIndex = 0; entityIndex < _activeEntities.Count; entityIndex++)
                {
                    ProtoEntity entity = _activeEntities[entityIndex];

                    // Player selection must never include enemy entities.
                    if (_aspect.UnitTeamPool.Get(entity).Value != UnitTeamId.Player)
                        continue;

                    IUnitView linkedView = _aspect.UnitViewLinkPool.Get(entity).View;

                    if (!ReferenceEquals(linkedView, requestedView))
                        continue;

                    if (!_aspect.SelectedPool.Has(entity))
                        _aspect.SelectedPool.Add(entity);

                    requestedView.SetSelected(true);
                    break;
                }
            }

            _requestedViews.Clear();
        }

        private bool ContainsPlayerViewRequest()
        {
            for (int requestedIndex = 0; requestedIndex < _requestedViews.Count; requestedIndex++)
            {
                IUnitView requestedView = _requestedViews[requestedIndex];
                if (requestedView == null)
                    continue;

                for (int entityIndex = 0; entityIndex < _activeEntities.Count; entityIndex++)
                {
                    ProtoEntity entity = _activeEntities[entityIndex];

                    if (_aspect.UnitTeamPool.Get(entity).Value != UnitTeamId.Player)
                        continue;

                    IUnitView linkedView = _aspect.UnitViewLinkPool.Get(entity).View;
                    if (ReferenceEquals(linkedView, requestedView))
                        return true;
                }
            }

            return false;
        }

        private void ClearSelection()
        {
            _selectedEntities.Clear();
            foreach (ProtoEntity entity in _selectedUnits)
                _selectedEntities.Add(entity);

            foreach (ProtoEntity entity in _selectedEntities)
            {
                if (_aspect.UnitViewLinkPool.Has(entity))
                {
                    IUnitView view = _aspect.UnitViewLinkPool.Get(entity).View;
                    if (view != null)
                        view.SetSelected(false);
                }

                _aspect.SelectedPool.Del(entity);
            }
        }
    }
}
