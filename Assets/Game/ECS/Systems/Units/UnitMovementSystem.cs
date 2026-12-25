
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.AI;
using Leopotam.EcsProto;

using Game.ECS.Aspects;
using Game.ECS.Components;
using Game.Shared.Contracts;
using Game.Shared.Services;

namespace Game.ECS.Systems.Units
{
    public sealed class UnitMovementSystem :
        IProtoInitSystem,
        IProtoRunSystem
    {
        private GameAspect _aspect;
        private UnitMoveCommandService _commands;
        private UnitFormationSettings _formationSettings;

        private ProtoIt _selectedUnits;

        private UnitPathSettings _pathSettings;

        private readonly List<ProtoEntity> _selectedEntities =
            new List<ProtoEntity>();

        public void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();

            _aspect =
                (GameAspect)world.Aspect(typeof(GameAspect));

            Dictionary<Type, object> services =
                systems.Services();

            _commands =
                services[typeof(UnitMoveCommandService)]
                as UnitMoveCommandService;

            _formationSettings =
                services[typeof(UnitFormationSettings)]
                as UnitFormationSettings;

            _selectedUnits = new ProtoIt(
                new[]
                {
                    typeof(Selected),
                    typeof(UnitMovement),
                    typeof(UnitViewLink),
                    typeof(FormationSlot)
                });

            _pathSettings =
                services[typeof(UnitPathSettings)]
                as UnitPathSettings;

            _selectedUnits.Init(world);
        }

        public void Run()
        {
            if (!_commands.TryConsume(out Vector3 destination))
                return;

            _selectedEntities.Clear();

            foreach (ProtoEntity entity in _selectedUnits)
                _selectedEntities.Add(entity);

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

                int itemsInRow =
                    Mathf.Min(columns, count - row * columns);

                float offsetX =
                    (column - (itemsInRow - 1) * 0.5f) *
                    _formationSettings.Spacing;

                float offsetZ =
                    (row - (rows - 1) * 0.5f) *
                    _formationSettings.Spacing;

                Vector3 offset = new Vector3(
                    offsetX,
                    0f,
                    offsetZ);

                Vector3 requestedPosition = destination + offset;

                if (!NavMesh.SamplePosition(
                    requestedPosition,
                    out NavMeshHit navHit,
                    _formationSettings.SampleDistance,
                    NavMesh.AllAreas))
                {
                    continue;
                }

                ref FormationSlot slot =
                    ref _aspect.FormationSlotPool.Get(entity);

                slot.Index = i;
                slot.Offset = offset;

                ref UnitMovement movement =
                    ref _aspect.UnitMovementPool.Get(entity);

                movement.Destination = navHit.position;

                movement.PathRefreshTimer = _pathSettings.RefreshInterval;

                ref UnitViewLink link =
                    ref _aspect.UnitViewLinkPool.Get(entity);

                IUnitView view = link.View;

                if (view == null)
                    continue;

                view.SetSpeed(movement.Speed);

                if (view.SetDestination(navHit.position))
                {
                    movement.HasDestination = true;
                    view.SetMovingAnimation(true);
                }
            }
        }
    }
}
