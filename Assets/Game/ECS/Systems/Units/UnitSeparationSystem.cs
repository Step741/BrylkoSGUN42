
using Game.ECS.Aspects;
using Game.ECS.Components;
using Game.Shared.Contracts;
using Game.Shared.Services;
using Leopotam.EcsProto;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.ECS.Systems.Units
{
    public sealed class UnitSeparationSystem :
        IProtoInitSystem,
        IProtoRunSystem
    {
        private GameAspect _aspect;
        private UnitSeparationSettings _settings;

        private ProtoIt _units;

        private readonly List<IUnitView> _views =
            new List<IUnitView>();

        private readonly List<Vector3> _positions =
            new List<Vector3>();

        private readonly List<Vector3> _displacements =
            new List<Vector3>();

        private const float MinDistanceSqr = 0.0001f;

        public void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();

            _aspect = (GameAspect)world.Aspect(typeof(GameAspect));

            Dictionary<Type, object> services =
                systems.Services();

            _settings =
                services[typeof(UnitSeparationSettings)]
                as UnitSeparationSettings;

            _units = new ProtoIt(
                new[]
                {
                    typeof(UnitMovement),
                    typeof(UnitViewLink)
                });

            _units.Init(world);
        }

        public void Run()
        {
            _views.Clear();
            _positions.Clear();
            _displacements.Clear();

            foreach (ProtoEntity entity in _units)
            {
                ref UnitMovement movement =
                    ref _aspect.UnitMovementPool.Get(entity);

                if (!movement.HasDestination)
                    continue;

                IUnitView view =
                    _aspect.UnitViewLinkPool.Get(entity).View;

                if (view == null || !view.IsOnNavMesh)
                    continue;

                _views.Add(view);
                _positions.Add(view.Position);
                _displacements.Add(Vector3.zero);
            }

            int count = _views.Count;

            if (count < 2)
                return;

            float radiusSqr =
                _settings.Radius * _settings.Radius;

            float deltaTime = Time.deltaTime;

            for (int i = 0; i < count; i++)
            {
                for (int j = i + 1; j < count; j++)
                {
                    Vector3 direction =
                        _positions[i] - _positions[j];

                    direction.y = 0f;

                    float distanceSqr =
                        direction.sqrMagnitude;

                    if (distanceSqr >= radiusSqr)
                        continue;

                    float distance;

                    if (distanceSqr < MinDistanceSqr)
                    {
                        float angle =
                            (i * 37 + j * 71) * Mathf.Deg2Rad;

                        direction = new Vector3(
                            Mathf.Cos(angle),
                            0f,
                            Mathf.Sin(angle));

                        distance = 0f;
                    }
                    else
                    {
                        distance = Mathf.Sqrt(distanceSqr);
                        direction /= distance;
                    }

                    float overlap =
                        _settings.Radius - distance;

                    Vector3 push =
                        direction *
                        (overlap * _settings.Strength *
                         deltaTime * 0.5f);

                    _displacements[i] += push;
                    _displacements[j] -= push;
                }
            }

            float maxDisplacement =
                _settings.MaxSpeed * deltaTime;

            float maxDisplacementSqr =
                maxDisplacement * maxDisplacement;

            for (int i = 0; i < count; i++)
            {
                Vector3 displacement = _displacements[i];

                if (displacement.sqrMagnitude >
                    maxDisplacementSqr)
                {
                    displacement =
                        displacement.normalized * maxDisplacement;
                }

                _views[i].ApplySeparation(displacement);
            }
        }
    }
}
