using System.Collections.Generic;
using UnityEngine;
using Leopotam.EcsProto;

using Game.ECS.Aspects;
using Game.ECS.Components;
using Game.Shared.Contracts;
using Game.Shared.Services;

namespace Game.ECS.Systems.Combat
{
    /// <summary>
    /// Sole owner of UnitDamageEvent entities. Applies each event once and
    /// deletes it regardless of whether its target still exists.
    /// </summary>
    public sealed class UnitDamageApplySystem : IProtoInitSystem, IProtoRunSystem
    {
        private ProtoWorld _world;
        private GameAspect _aspect;
        private UnitCombatSettings _settings;
        private ProtoIt _damageEvents;

        private readonly List<ProtoEntity> _eventsToProcess =
            new List<ProtoEntity>();

        public void Init(IProtoSystems systems)
        {
            _world = systems.World();
            _aspect = (GameAspect)_world.Aspect(typeof(GameAspect));

            Dictionary<System.Type, object> services = systems.Services();
            _settings = EcsServiceResolver.Get<UnitCombatSettings>(services);

            _damageEvents = new ProtoIt(new[]
            {
                typeof(UnitDamageEvent)
            });
            _damageEvents.Init(_world);
        }

        public void Run()
        {
            _eventsToProcess.Clear();
            foreach (ProtoEntity eventEntity in _damageEvents)
                _eventsToProcess.Add(eventEntity);

            foreach (ProtoEntity eventEntity in _eventsToProcess)
            {
                if (!_aspect.UnitDamageEventPool.Has(eventEntity))
                    continue;

                UnitDamageEvent damage =
                    _aspect.UnitDamageEventPool.Get(eventEntity);

                if (_aspect.UnitHealthPool.Has(damage.Target))
                {
                    ref UnitHealth health =
                        ref _aspect.UnitHealthPool.Get(damage.Target);

                    if (!health.IsDead)
                    {
                        health.Current = Mathf.Max(
                            0f,
                            health.Current - Mathf.Max(0f, damage.Amount));

                        if (health.IsDead)
                            HandleUnitDeath(damage.Target);
                    }
                }

                // This system is the only owner that consumes damage events.
                _world.DelEntity(eventEntity);
            }
        }

        private void HandleUnitDeath(ProtoEntity entity)
        {
            if (_aspect.UnitMovementPool.Has(entity))
            {
                _aspect.UnitMovementPool.Get(entity).HasDestination = false;
            }

            if (_aspect.UnitViewLinkPool.Has(entity))
            {
                IUnitView view = _aspect.UnitViewLinkPool.Get(entity).View;
                if (!IsMissingView(view))
                {
                    view.StopMovement();
                    view.SetSelected(false);
                }
            }

            if (_aspect.SelectedPool.Has(entity))
                _aspect.SelectedPool.Del(entity);

            if (_aspect.UnitAnimationStatePool.Has(entity))
            {
                _aspect.UnitAnimationStatePool.Get(entity).Current =
                    UnitAnimationId.Death;
            }

            if (!_aspect.UnitDeathStatePool.Has(entity))
            {
                ref UnitDeathState death =
                    ref _aspect.UnitDeathStatePool.Add(entity);
                death.RemainingAnimationTime = _settings.DeathAnimationDuration;
                death.RetryTimer = 0f;
                death.ReturnFailureLogged = false;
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
