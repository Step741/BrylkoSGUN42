using UnityEngine;
using Leopotam.EcsProto;

using Game.ECS.Aspects;
using Game.ECS.Components;
using Game.Shared.Contracts;
using Game.Shared.Services;

namespace Game.ECS.Systems.Combat
{
    /// <summary>
    /// Periodically searches for the nearest living hostile for every idle unit.
    /// Units with an existing combat target (manual or automatic) are excluded.
    /// Units following a player movement order are also skipped until they stop.
    /// The same logic applies to Player and Enemy teams.
    /// </summary>
    public sealed class UnitAutoCombatSearchSystem : IProtoInitSystem, IProtoRunSystem
    {
        private GameAspect _aspect;
        private UnitCombatSettings _settings;
        private ProtoIt _searchers;
        private ProtoIt _allUnits;

        public void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();
            _aspect = (GameAspect)world.Aspect(typeof(GameAspect));

            var services = systems.Services();
            _settings = EcsServiceResolver.Get<UnitCombatSettings>(services);

            _searchers = new ProtoIt(new[]
            {
                typeof(UnitAutoCombatSearchTimer),
                typeof(UnitTeam),
                typeof(UnitHealth),
                typeof(UnitMovement),
                typeof(UnitViewLink),
                typeof(UnitAnimationState)
            });
            _searchers.Init(world);

            _allUnits = new ProtoIt(new[]
            {
                typeof(UnitTeam),
                typeof(UnitHealth),
                typeof(UnitViewLink)
            });
            _allUnits.Init(world);
        }

        public void Run()
        {
            float deltaTime = Time.deltaTime;
            float searchRadiusSqr =
                _settings.AutoSearchRadius * _settings.AutoSearchRadius;

            foreach (ProtoEntity unit in _searchers)
            {
                if (_aspect.UnitHealthPool.Get(unit).IsDead ||
                    _aspect.UnitDeathStatePool.Has(unit))
                {
                    continue;
                }

                // A manual attack order and an already acquired auto-target both
                // keep UnitCombatTarget. Do not replace either target here.
                if (_aspect.UnitCombatTargetPool.Has(unit))
                    continue;

                ref UnitMovement movement =
                    ref _aspect.UnitMovementPool.Get(unit);

                // An active player movement order has priority over auto-combat.
                if (movement.HasDestination)
                {
                    _aspect.UnitAutoCombatSearchTimerPool.Get(unit).RemainingTime =
                        _settings.AutoSearchInterval;
                    continue;
                }

                ref UnitAutoCombatSearchTimer timer =
                    ref _aspect.UnitAutoCombatSearchTimerPool.Get(unit);
                timer.RemainingTime -= deltaTime;
                if (timer.RemainingTime > 0f)
                    continue;

                timer.RemainingTime = _settings.AutoSearchInterval;

                if (!TryFindNearestHostile(unit, searchRadiusSqr, out ProtoEntity target))
                    continue;

                ref UnitCombatTarget combatTarget =
                    ref _aspect.UnitCombatTargetPool.Add(unit);
                combatTarget.Target = target;
                combatTarget.PathRefreshTimer = 0f;
                combatTarget.AttackCooldownRemaining = 0f;
                combatTarget.AttackAnimationRemaining = 0f;

                movement.HasDestination = false;
                movement.PathRefreshTimer = 0f;

                IUnitView view = _aspect.UnitViewLinkPool.Get(unit).View;
                if (!IsMissingView(view))
                    view.StopMovement();

                _aspect.UnitAnimationStatePool.Get(unit).Current =
                    UnitAnimationId.Idle;
            }
        }

        private bool TryFindNearestHostile(
            ProtoEntity seeker,
            float maxDistanceSqr,
            out ProtoEntity nearestTarget)
        {
            nearestTarget = default;
            bool foundTarget = false;
            float nearestDistanceSqr = maxDistanceSqr;
            UnitTeamId seekerTeam = _aspect.UnitTeamPool.Get(seeker).Value;

            IUnitView seekerView = _aspect.UnitViewLinkPool.Get(seeker).View;
            if (IsMissingView(seekerView) || !seekerView.IsActive)
                return false;

            foreach (ProtoEntity candidate in _allUnits)
            {
                if (candidate.Equals(seeker) ||
                    _aspect.UnitHealthPool.Get(candidate).IsDead ||
                    _aspect.UnitDeathStatePool.Has(candidate) ||
                    _aspect.UnitTeamPool.Get(candidate).Value == seekerTeam)
                {
                    continue;
                }

                IUnitView candidateView =
                    _aspect.UnitViewLinkPool.Get(candidate).View;
                if (IsMissingView(candidateView) || !candidateView.IsActive)
                    continue;

                Vector3 offset = candidateView.Position - seekerView.Position;
                offset.y = 0f;
                float distanceSqr = offset.sqrMagnitude;

                if (distanceSqr >= nearestDistanceSqr)
                    continue;

                nearestDistanceSqr = distanceSqr;
                nearestTarget = candidate;
                foundTarget = true;
            }

            return foundTarget;
        }

        private static bool IsMissingView(IUnitView view)
        {
            if (ReferenceEquals(view, null))
                return true;

            return view is UnityEngine.Object unityObject && unityObject == null;
        }
    }
}
