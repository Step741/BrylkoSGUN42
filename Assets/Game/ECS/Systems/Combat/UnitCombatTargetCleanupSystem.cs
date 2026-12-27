using System.Collections.Generic;
using Leopotam.EcsProto;

using Game.ECS.Aspects;
using Game.ECS.Components;
using Game.Shared.Contracts;

namespace Game.ECS.Systems.Combat
{
    /// <summary>
    /// Removes every combat target whose target is dead, deleted, or belongs
    /// to the same team. This makes all attackers drop a killed target together.
    /// </summary>
    public sealed class UnitCombatTargetCleanupSystem : IProtoInitSystem, IProtoRunSystem
    {
        private GameAspect _aspect;
        private ProtoIt _attackers;

        private readonly List<ProtoEntity> _attackersToClear =
            new List<ProtoEntity>();

        public void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();
            _aspect = (GameAspect)world.Aspect(typeof(GameAspect));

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
            _attackersToClear.Clear();

            foreach (ProtoEntity attacker in _attackers)
            {
                ref UnitCombatTarget combatTarget =
                    ref _aspect.UnitCombatTargetPool.Get(attacker);

                ProtoEntity target = combatTarget.Target;

                bool invalidTarget =
                    !_aspect.UnitHealthPool.Has(target) ||
                    !_aspect.UnitTeamPool.Has(target) ||
                    !_aspect.UnitViewLinkPool.Has(target);

                if (!invalidTarget)
                {
                    invalidTarget =
                        _aspect.UnitHealthPool.Get(target).IsDead ||
                        _aspect.UnitTeamPool.Get(target).Value ==
                            _aspect.UnitTeamPool.Get(attacker).Value ||
                        IsMissingView(_aspect.UnitViewLinkPool.Get(target).View);
                }

                bool deadAttacker = _aspect.UnitHealthPool.Get(attacker).IsDead;
                if (invalidTarget || deadAttacker)
                    _attackersToClear.Add(attacker);
            }

            foreach (ProtoEntity attacker in _attackersToClear)
            {
                if (!_aspect.UnitCombatTargetPool.Has(attacker))
                    continue;

                _aspect.UnitCombatTargetPool.Del(attacker);
                _aspect.UnitMovementPool.Get(attacker).HasDestination = false;

                IUnitView view = _aspect.UnitViewLinkPool.Get(attacker).View;
                if (!IsMissingView(view))
                    view.StopMovement();

                if (!_aspect.UnitHealthPool.Get(attacker).IsDead)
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
