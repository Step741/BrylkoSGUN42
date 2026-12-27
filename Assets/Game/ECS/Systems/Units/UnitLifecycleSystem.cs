using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Leopotam.EcsProto;

using Game.ECS.Aspects;
using Game.ECS.Components;
using Game.Shared;
using Game.Shared.Contracts;
using Game.Shared.Services;

namespace Game.ECS.Systems.Units
{
    public sealed class UnitLifecycleSystem : IProtoInitSystem, IProtoRunSystem
    {
        private const int SpawnAttemptsPerUnit = 30;
        private const float MinimumSpawnSeparation = 0.5f;
        private const float DefaultUnitHealth = 100f;

        private ProtoWorld _world;
        private GameAspect _aspect;
        private IUnitViewPool _viewPool;
        private UnitCommandService _commands;
        private UnitSpawnSettings _spawnSettings;
        private IUnitViewRegistry _viewRegistry;

        private ProtoIt _activeUnits;
        private ProtoIt _selectedUnits;

        private readonly List<ProtoEntity> _entitiesToRelease = new List<ProtoEntity>();
        private readonly List<Vector3> _spawnPositions = new List<Vector3>();
        private readonly List<IUnitView> _acquiredViews = new List<IUnitView>();
        private readonly List<ProtoEntity> _createdEntities = new List<ProtoEntity>();

        public void Init(IProtoSystems systems)
        {
            _world = systems.World();
            _aspect = (GameAspect)_world.Aspect(typeof(GameAspect));

            Dictionary<Type, object> services = systems.Services();
            _viewPool = EcsServiceResolver.Get<IUnitViewPool>(services);
            _commands = EcsServiceResolver.Get<UnitCommandService>(services);
            _spawnSettings = EcsServiceResolver.Get<UnitSpawnSettings>(services);
            _viewRegistry = EcsServiceResolver.Get<IUnitViewRegistry>(services);

            _activeUnits = new ProtoIt(new[]
            {
                typeof(UnitViewId),
                typeof(UnitViewLink)
            });
            _activeUnits.Init(_world);

            _selectedUnits = new ProtoIt(new[]
            {
                typeof(Selected),
                typeof(UnitViewId),
                typeof(UnitViewLink)
            });
            _selectedUnits.Init(_world);
        }

        public void Run()
        {
            bool releaseAll = _commands.ConsumeReleaseAll();
            bool releaseSelected = _commands.ConsumeReleaseSelected();

            if (releaseAll)
                ReleaseAllUnits();
            else if (releaseSelected)
                ReleaseSelectedUnits();

            while (_commands.TryDequeueSpawn(out UnitSpawnRequest request))
                SpawnUnits(request.ViewId, request.Count);
        }

        private void SpawnUnits(int viewId, int count)
        {
            if (count <= 0)
                return;

            if (!TryResolveTeam(viewId, out UnitTeamId teamId))
            {
                Debug.LogWarning(
                    $"Reinforcement rejected: no team is configured for view ID {viewId}.");
                return;
            }

            if (_spawnSettings == null || _spawnSettings.SpawnPoint == null)
            {
                Debug.LogWarning("Reinforcement rejected: spawn point is not configured.");
                return;
            }

            int freeCount = _viewPool.GetFreeCount(viewId);
            if (!_viewPool.HasFreeCount(viewId, count))
            {
                Debug.LogWarning(
                    $"Reinforcement rejected: view ID {viewId} requested {count}, " +
                    $"but only {freeCount} are free. No units were created.");
                return;
            }

            if (!TryBuildSpawnPositions(count))
            {
                _spawnPositions.Clear();
                Debug.LogWarning(
                    $"Reinforcement rejected: could not find {count} valid " +
                    "spawn positions on the NavMesh. No units were created.");
                return;
            }

            _acquiredViews.Clear();
            _createdEntities.Clear();

            for (int i = 0; i < count; i++)
            {
                if (_viewPool.TryGet(
                    viewId,
                    _spawnPositions[i],
                    Quaternion.identity,
                    out IUnitView view))
                {
                    _acquiredViews.Add(view);
                    continue;
                }

                ReturnAcquiredViews(viewId);
                Debug.LogWarning(
                    $"Reinforcement rejected: pool acquisition failed for " +
                    $"view ID {viewId}. No ECS entities were created.");
                _spawnPositions.Clear();
                return;
            }

            try
            {
                for (int i = 0; i < count; i++)
                    CreateUnitEntity(viewId, teamId, _acquiredViews[i]);

                _spawnPositions.Clear();
                _acquiredViews.Clear();
                _createdEntities.Clear();
            }
            catch (Exception exception)
            {
                for (int i = _createdEntities.Count - 1; i >= 0; i--)
                {
                    IUnitView view = _acquiredViews[i];
                    _viewRegistry.Unregister(view);
                    _world.DelEntity(_createdEntities[i]);
                }

                ReturnAcquiredViews(viewId);
                _spawnPositions.Clear();

                Debug.LogError(
                    $"Reinforcement failed and was rolled back. " +
                    $"View ID: {viewId}, count: {count}. " +
                    $"Reason: {exception.Message}");
            }
        }

        private bool TryBuildSpawnPositions(int count)
        {
            _spawnPositions.Clear();

            for (int unitIndex = 0; unitIndex < count; unitIndex++)
            {
                bool foundPosition = false;

                for (int attempt = 0; attempt < SpawnAttemptsPerUnit; attempt++)
                {
                    Vector2 offset =
                        UnityEngine.Random.insideUnitCircle * _spawnSettings.SpawnRadius;
                    Vector3 candidate = _spawnSettings.SpawnPoint.position +
                        new Vector3(offset.x, 0f, offset.y);

                    if (!NavMesh.SamplePosition(
                        candidate,
                        out NavMeshHit hit,
                        _spawnSettings.SampleDistance,
                        NavMesh.AllAreas))
                        continue;

                    if (!IsFarEnoughFromPreviousSpawns(hit.position))
                        continue;

                    _spawnPositions.Add(hit.position);
                    foundPosition = true;
                    break;
                }

                if (!foundPosition)
                    return false;
            }

            return true;
        }

        private bool IsFarEnoughFromPreviousSpawns(Vector3 position)
        {
            float minDistanceSqr = MinimumSpawnSeparation * MinimumSpawnSeparation;

            for (int i = 0; i < _spawnPositions.Count; i++)
            {
                Vector3 delta = position - _spawnPositions[i];
                delta.y = 0f;
                if (delta.sqrMagnitude < minDistanceSqr)
                    return false;
            }

            return true;
        }

        private void CreateUnitEntity(int viewId, UnitTeamId teamId, IUnitView view)
        {
            ref UnitViewId id =
                ref _aspect.UnitViewIdPool.NewEntity(out ProtoEntity entity);

            _createdEntities.Add(entity);
            id.Value = viewId;

            ref UnitTeam team = ref _aspect.UnitTeamPool.Add(entity);
            team.Value = teamId;

            ref UnitHealth health = ref _aspect.UnitHealthPool.Add(entity);
            health.Current = DefaultUnitHealth;
            health.Max = DefaultUnitHealth;

            ref UnitAutoCombatSearchTimer autoCombatTimer =
                ref _aspect.UnitAutoCombatSearchTimerPool.Add(entity);
            autoCombatTimer.RemainingTime = 0f;

            ref UnitAnimationState animation =
                ref _aspect.UnitAnimationStatePool.Add(entity);
            animation.Current = UnitAnimationId.Idle;
            animation.LastApplied = UnitAnimationId.Idle;
            animation.HasApplied = false;

            _viewRegistry.Register(view);

            ref UnitViewLink link = ref _aspect.UnitViewLinkPool.Add(entity);
            link.View = view;

            ref UnitMovement movement = ref _aspect.UnitMovementPool.Add(entity);
            movement.Speed = _spawnSettings.DefaultSpeed;
            movement.Destination = view.Position;
            movement.PathRefreshTimer = 0f;
            movement.HasDestination = false;

            ref FormationSlot slot = ref _aspect.FormationSlotPool.Add(entity);
            slot.Index = 0;
            slot.Offset = Vector3.zero;
        }

        private static bool TryResolveTeam(int viewId, out UnitTeamId teamId)
        {
            switch (viewId)
            {
                case UnitViewIds.Worker:
                case UnitViewIds.Soldier:
                    teamId = UnitTeamId.Player;
                    return true;
                case UnitViewIds.Enemy:
                    teamId = UnitTeamId.Enemy;
                    return true;
                default:
                    teamId = default;
                    return false;
            }
        }

        private void ReturnAcquiredViews(int viewId)
        {
            for (int i = 0; i < _acquiredViews.Count; i++)
            {
                IUnitView view = _acquiredViews[i];
                _viewRegistry.Unregister(view);
                _viewPool.Return(viewId, view);
            }

            _acquiredViews.Clear();
            _createdEntities.Clear();
        }

        private void ReleaseSelectedUnits()
        {
            _entitiesToRelease.Clear();
            foreach (ProtoEntity entity in _selectedUnits)
                _entitiesToRelease.Add(entity);
            ReleaseEntities(_entitiesToRelease);
        }

        private void ReleaseAllUnits()
        {
            _entitiesToRelease.Clear();
            foreach (ProtoEntity entity in _activeUnits)
                _entitiesToRelease.Add(entity);
            ReleaseEntities(_entitiesToRelease);
        }

        private void ReleaseEntities(List<ProtoEntity> entities)
        {
            foreach (ProtoEntity entity in entities)
            {
                if (!_aspect.UnitViewIdPool.Has(entity) ||
                    !_aspect.UnitViewLinkPool.Has(entity))
                    continue;

                int viewId = _aspect.UnitViewIdPool.Get(entity).Value;
                IUnitView view = _aspect.UnitViewLinkPool.Get(entity).View;

                if (IsMissingView(view))
                {
                    _viewRegistry.Unregister(view);
                    _world.DelEntity(entity);
                    continue;
                }

                if (!_viewPool.Return(viewId, view))
                {
                    Debug.LogError(
                        $"Could not return view ID {viewId} to its pool. " +
                        "The ECS entity was kept to avoid desynchronization.");
                    continue;
                }

                _viewRegistry.Unregister(view);
                _world.DelEntity(entity);
            }

            entities.Clear();
        }

        private static bool IsMissingView(IUnitView view)
        {
            if (ReferenceEquals(view, null))
                return true;

            return view is UnityEngine.Object unityObject && unityObject == null;
        }
    }
}
