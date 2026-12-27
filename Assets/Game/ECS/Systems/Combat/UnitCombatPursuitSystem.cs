using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Leopotam.EcsProto;

using Game.ECS.Aspects;
using Game.ECS.Components;
using Game.Shared.Contracts;
using Game.Shared.Services;

namespace Game.ECS.Systems.Combat
{
    /// <summary>
    /// Moves units with a manual attack order toward their target. Path requests
    /// are throttled by a timer stored in UnitCombatTarget.
    /// </summary>
    public sealed class UnitCombatPursuitSystem : IProtoInitSystem, IProtoRunSystem
    {
        private GameAspect _aspect;
        private UnitCombatSettings _settings;
        private ProtoIt _attackers;

        private readonly List<ProtoEntity> _invalidAttackers =
            new List<ProtoEntity>();

        public void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();
            _aspect = (GameAspect)world.Aspect(typeof(GameAspect));

            Dictionary<System.Type, object> services = systems.Services();
            _settings = EcsServiceResolver.Get<UnitCombatSettings>(services);

            _attackers = new ProtoIt(new[]
            {
                typeof(UnitCombatTarget),
                typeof(UnitTeam),
                typeof(UnitHealth),
                typeof(UnitMovement),
                typeof(UnitViewLink),
                typeof(UnitAnimationState)
            });
            _attackers.Init(world);
        }

        public void Run()
        {
            float deltaTime = Time.deltaTime;
            _invalidAttackers.Clear();

            foreach (ProtoEntity attacker in _attackers)
            {
                if (_aspect.UnitTeamPool.Get(attacker).Value != UnitTeamId.Player ||
                    _aspect.UnitHealthPool.Get(attacker).IsDead)
                {
                    _invalidAttackers.Add(attacker);
                    continue;
                }

                ref UnitCombatTarget combatTarget =
                    ref _aspect.UnitCombatTargetPool.Get(attacker);

                if (!_aspect.UnitHealthPool.Has(combatTarget.Target) ||
                    _aspect.UnitHealthPool.Get(combatTarget.Target).IsDead ||
                    !_aspect.UnitTeamPool.Has(combatTarget.Target) ||
                    _aspect.UnitTeamPool.Get(combatTarget.Target).Value != UnitTeamId.Enemy ||
                    !_aspect.UnitViewLinkPool.Has(combatTarget.Target))
                {
                    _invalidAttackers.Add(attacker);
                    continue;
                }

                IUnitView attackerView =
                    _aspect.UnitViewLinkPool.Get(attacker).View;
                IUnitView targetView =
                    _aspect.UnitViewLinkPool.Get(combatTarget.Target).View;

                if (IsMissingView(attackerView) || IsMissingView(targetView) ||
                    !attackerView.IsOnNavMesh)
                {
                    _invalidAttackers.Add(attacker);
                    continue;
                }

                Vector3 toTarget = targetView.Position - attackerView.Position;
                toTarget.y = 0f;
                bool inRange = toTarget.sqrMagnitude <=
                    _settings.AttackRange * _settings.AttackRange;

                ref UnitMovement movement =
                    ref _aspect.UnitMovementPool.Get(attacker);
                ref UnitAnimationState animation =
                    ref _aspect.UnitAnimationStatePool.Get(attacker);

                if (inRange)
                {
                    if (movement.HasDestination || attackerView.HasPath ||
                        attackerView.VelocitySqrMagnitude > 0.0001f)
                    {
                        attackerView.StopMovement();
                        movement.HasDestination = false;
                    }

                    if (animation.Current == UnitAnimationId.Run)
                        animation.Current = UnitAnimationId.Idle;

                    combatTarget.PathRefreshTimer = 0f;
                    continue;
                }

                combatTarget.PathRefreshTimer -= deltaTime;
                if (movement.HasDestination && combatTarget.PathRefreshTimer > 0f)
                    continue;

                if (NavMesh.SamplePosition(
                    targetView.Position,
                    out NavMeshHit hit,
                    _settings.NavMeshSampleDistance,
                    NavMesh.AllAreas))
                {
                    if (attackerView.SetDestination(hit.position))
                    {
                        movement.Destination = hit.position;
                        movement.HasDestination = true;
                        movement.PathRefreshTimer = _settings.PursuitRefreshInterval;
                        animation.Current = UnitAnimationId.Run;
                    }
                }

                combatTarget.PathRefreshTimer = _settings.PursuitRefreshInterval;
            }

            ClearInvalidAttackers();
        }

        private void ClearInvalidAttackers()
        {
            foreach (ProtoEntity attacker in _invalidAttackers)
            {
                if (!_aspect.UnitCombatTargetPool.Has(attacker))
                    continue;

                _aspect.UnitCombatTargetPool.Del(attacker);

                if (_aspect.UnitMovementPool.Has(attacker))
                    _aspect.UnitMovementPool.Get(attacker).HasDestination = false;

                if (_aspect.UnitViewLinkPool.Has(attacker))
                {
                    IUnitView view = _aspect.UnitViewLinkPool.Get(attacker).View;
                    if (!IsMissingView(view))
                        view.StopMovement();
                }

                if (_aspect.UnitHealthPool.Has(attacker) &&
                    !_aspect.UnitHealthPool.Get(attacker).IsDead &&
                    _aspect.UnitAnimationStatePool.Has(attacker))
                {
                    _aspect.UnitAnimationStatePool.Get(attacker).Current =
                        UnitAnimationId.Idle;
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
