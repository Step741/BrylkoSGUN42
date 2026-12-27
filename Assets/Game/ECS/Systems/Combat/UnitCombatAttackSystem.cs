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
    /// Produces one-shot damage events at a fixed attack cooldown while the
    /// attacker is within range. The attack animation is returned to Idle/Run
    /// after its configured one-shot duration.
    /// </summary>
    public sealed class UnitCombatAttackSystem : IProtoInitSystem, IProtoRunSystem
    {
        private GameAspect _aspect;
        private UnitCombatSettings _settings;
        private ProtoIt _attackers;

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

            foreach (ProtoEntity attacker in _attackers)
            {
                if (_aspect.UnitTeamPool.Get(attacker).Value != UnitTeamId.Player ||
                    _aspect.UnitHealthPool.Get(attacker).IsDead)
                {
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
                    continue;
                }

                IUnitView attackerView =
                    _aspect.UnitViewLinkPool.Get(attacker).View;
                IUnitView targetView =
                    _aspect.UnitViewLinkPool.Get(combatTarget.Target).View;

                if (IsMissingView(attackerView) || IsMissingView(targetView))
                    continue;

                Vector3 toTarget = targetView.Position - attackerView.Position;
                toTarget.y = 0f;
                float rangeSqr = _settings.AttackRange * _settings.AttackRange;
                if (toTarget.sqrMagnitude > rangeSqr)
                    continue;

                combatTarget.AttackCooldownRemaining = Mathf.Max(
                    0f,
                    combatTarget.AttackCooldownRemaining - deltaTime);

                if (combatTarget.AttackAnimationRemaining > 0f)
                {
                    combatTarget.AttackAnimationRemaining = Mathf.Max(
                        0f,
                        combatTarget.AttackAnimationRemaining - deltaTime);

                    if (combatTarget.AttackAnimationRemaining <= 0f)
                    {
                        ref UnitAnimationState currentAnimation =
                            ref _aspect.UnitAnimationStatePool.Get(attacker);

                        if (currentAnimation.Current == UnitAnimationId.Attack)
                        {
                            currentAnimation.Current =
                                _aspect.UnitMovementPool.Get(attacker).HasDestination
                                    ? UnitAnimationId.Run
                                    : UnitAnimationId.Idle;
                        }
                    }
                }

                if (combatTarget.AttackCooldownRemaining > 0f)
                    continue;

                CreateDamageEvent(combatTarget.Target, _settings.Damage);

                combatTarget.AttackCooldownRemaining = _settings.AttackCooldown;
                combatTarget.AttackAnimationRemaining =
                    _settings.AttackAnimationDuration;

                _aspect.UnitAnimationStatePool.Get(attacker).Current =
                    UnitAnimationId.Attack;
            }
        }

        private void CreateDamageEvent(ProtoEntity target, float amount)
        {
            ref UnitDamageEvent damage =
                ref _aspect.UnitDamageEventPool.NewEntity(out ProtoEntity damageEntity);

            damage.Target = target;
            damage.Amount = amount;
        }

        private static bool IsMissingView(IUnitView view)
        {
            if (ReferenceEquals(view, null))
                return true;

            return view is UnityEngine.Object unityObject && unityObject == null;
        }
    }
}
