using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Leopotam.EcsProto;

using Game.ECS.Aspects;
using Game.ECS.Components;
using Game.Shared.Contracts;
using Game.Shared.Services;

namespace Game.ECS.Systems.Units
{
    public sealed class UnitMovementSystem : IProtoInitSystem, IProtoRunSystem
    {
        private GameAspect _aspect;
        private UnitMoveCommandService _commands;
        private UnitFormationSettings _formationSettings;
        private UnitPathSettings _pathSettings;
        private ProtoIt _selectedUnits;

        private readonly List<ProtoEntity> _selectedEntities =
            new List<ProtoEntity>();

        public void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();
            _aspect = (GameAspect)world.Aspect(typeof(GameAspect));

            Dictionary<System.Type, object> services = systems.Services();

            _commands = services[typeof(UnitMoveCommandService)]
                as UnitMoveCommandService;

            _formationSettings = services[typeof(UnitFormationSettings)]
                as UnitFormationSettings;

            _pathSettings = services[typeof(UnitPathSettings)]
                as UnitPathSettings;

            _selectedUnits = new ProtoIt(new[]
            {
                typeof(Selected),
                typeof(UnitTeam),
                typeof(UnitMovement),
                typeof(UnitViewLink),
                typeof(FormationSlot),
                typeof(UnitAnimationState)
            });

            _selectedUnits.Init(world);
        }

        public void Run()
        {
            if (!_commands.TryConsume(out Vector3 destination))
                return;

            _selectedEntities.Clear();

            foreach (ProtoEntity entity in _selectedUnits)
            {
                if (_aspect.UnitTeamPool.Get(entity).Value == UnitTeamId.Player)
                    _selectedEntities.Add(entity);
            }

            int count = _selectedEntities.Count;
            if (count == 0)
                return;

            int columns = Mathf.CeilToInt(Mathf.Sqrt(count));
            int rows = Mathf.CeilToInt((float)count / columns);

            for (int i = 0; i < count; i++)
            {
                ProtoEntity entity = _selectedEntities[i];
                int row = i / columns;
                int column = i % columns;

                int itemsInRow = Mathf.Min(columns, count - row * columns);
                float offsetX =
                    (column - (itemsInRow - 1) * 0.5f) *
                    _formationSettings.Spacing;
                float offsetZ =
                    (row - (rows - 1) * 0.5f) *
                    _formationSettings.Spacing;

                Vector3 offset = new Vector3(offsetX, 0f, offsetZ);
                Vector3 requestedPosition = destination + offset;

                if (!NavMesh.SamplePosition(
                    requestedPosition,
                    out NavMeshHit navHit,
                    _formationSettings.SampleDistance,
                    NavMesh.AllAreas))
                    continue;

                ref FormationSlot slot =
                    ref _aspect.FormationSlotPool.Get(entity);
                slot.Index = i;
                slot.Offset = offset;

                ref UnitMovement movement =
                    ref _aspect.UnitMovementPool.Get(entity);
                movement.Destination = navHit.position;
                movement.PathRefreshTimer = _pathSettings.RefreshInterval;
                movement.HasDestination = false;

                IUnitView view = _aspect.UnitViewLinkPool.Get(entity).View;
                if (IsMissingView(view))
                    continue;

                view.SetSpeed(movement.Speed);

                ref UnitAnimationState animation =
                    ref _aspect.UnitAnimationStatePool.Get(entity);

                if (view.SetDestination(navHit.position))
                {
                    movement.HasDestination = true;
                    if (!_aspect.UnitManualMoveOrderPool.Has(entity))
                        _aspect.UnitManualMoveOrderPool.Add(entity);
                    animation.Current = UnitAnimationId.Run;
                }
                else
                {
                    movement.HasDestination = false;
                    if (_aspect.UnitManualMoveOrderPool.Has(entity))
                        _aspect.UnitManualMoveOrderPool.Del(entity);
                    animation.Current = UnitAnimationId.Idle;
                }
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
