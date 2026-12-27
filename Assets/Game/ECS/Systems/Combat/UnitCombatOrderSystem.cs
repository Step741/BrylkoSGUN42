using System;
using System.Collections.Generic;
using Leopotam.EcsProto;

using Game.ECS.Aspects;
using Game.ECS.Components;
using Game.Shared.Contracts;
using Game.Shared.Services;

namespace Game.ECS.Systems.Combat
{
    /// <summary>
    /// Converts the view reference received from the input bridge into an ECS
    /// target entity and assigns that target to every currently selected
    /// living player unit. Also handles cancellation before a ground-move order.
    /// </summary>
    public sealed class UnitCombatOrderSystem : IProtoInitSystem, IProtoRunSystem
    {
        private GameAspect _aspect;
        private UnitAttackCommandService _commands;

        private ProtoIt _activeUnits;
        private ProtoIt _selectedPlayerUnits;

        public void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();
            _aspect = (GameAspect)world.Aspect(typeof(GameAspect));

            Dictionary<Type, object> services = systems.Services();
            _commands = EcsServiceResolver.Get<UnitAttackCommandService>(services);

            _activeUnits = new ProtoIt(new[]
            {
                typeof(UnitTeam),
                typeof(UnitHealth),
                typeof(UnitViewLink)
            });
            _activeUnits.Init(world);

            _selectedPlayerUnits = new ProtoIt(new[]
            {
                typeof(Selected),
                typeof(UnitTeam),
                typeof(UnitHealth),
                typeof(UnitMovement),
                typeof(UnitViewLink),
                typeof(UnitAnimationState)
            });
            _selectedPlayerUnits.Init(world);
        }

        public void Run()
        {
            if (_commands.ConsumeCancelSelected())
                CancelSelectedAttackOrders();

            if (_commands.TryConsumeAttack(out IUnitView requestedTarget))
                AssignAttackOrder(requestedTarget);
        }

        private void CancelSelectedAttackOrders()
        {
            foreach (ProtoEntity entity in _selectedPlayerUnits)
            {
                if (_aspect.UnitTeamPool.Get(entity).Value != UnitTeamId.Player ||
                    _aspect.UnitHealthPool.Get(entity).IsDead ||
                    !_aspect.UnitCombatTargetPool.Has(entity))
                {
                    continue;
                }

                _aspect.UnitCombatTargetPool.Del(entity);

                ref UnitMovement movement =
                    ref _aspect.UnitMovementPool.Get(entity);
                movement.HasDestination = false;

                IUnitView view = _aspect.UnitViewLinkPool.Get(entity).View;
                if (!IsMissingView(view))
                    view.StopMovement();

                ref UnitAnimationState animation =
                    ref _aspect.UnitAnimationStatePool.Get(entity);
                animation.Current = UnitAnimationId.Idle;
            }
        }

        private void AssignAttackOrder(IUnitView requestedTarget)
        {
            if (IsMissingView(requestedTarget) || !requestedTarget.IsActive)
                return;

            if (!TryFindLivingEnemy(requestedTarget, out ProtoEntity targetEntity))
                return;

            foreach (ProtoEntity attacker in _selectedPlayerUnits)
            {
                if (_aspect.UnitTeamPool.Get(attacker).Value != UnitTeamId.Player ||
                    _aspect.UnitHealthPool.Get(attacker).IsDead)
                {
                    continue;
                }

                if (_aspect.UnitCombatTargetPool.Has(attacker))
                {
                    ref UnitCombatTarget currentTarget =
                        ref _aspect.UnitCombatTargetPool.Get(attacker);
                    currentTarget.Target = targetEntity;
                    currentTarget.PathRefreshTimer = 0f;
                    currentTarget.AttackCooldownRemaining = 0f;
                    currentTarget.AttackAnimationRemaining = 0f;
                }
                else
                {
                    ref UnitCombatTarget newTarget =
                        ref _aspect.UnitCombatTargetPool.Add(attacker);
                    newTarget.Target = targetEntity;
                    newTarget.PathRefreshTimer = 0f;
                    newTarget.AttackCooldownRemaining = 0f;
                    newTarget.AttackAnimationRemaining = 0f;
                }

                ref UnitMovement movement =
                    ref _aspect.UnitMovementPool.Get(attacker);
                movement.HasDestination = false;
                movement.PathRefreshTimer = 0f;

                IUnitView attackerView =
                    _aspect.UnitViewLinkPool.Get(attacker).View;
                if (!IsMissingView(attackerView))
                    attackerView.StopMovement();

                ref UnitAnimationState animation =
                    ref _aspect.UnitAnimationStatePool.Get(attacker);
                animation.Current = UnitAnimationId.Idle;
            }
        }

        private bool TryFindLivingEnemy(
            IUnitView requestedView,
            out ProtoEntity targetEntity)
        {
            targetEntity = default;

            foreach (ProtoEntity entity in _activeUnits)
            {
                IUnitView registeredView =
                    _aspect.UnitViewLinkPool.Get(entity).View;

                if (!ReferenceEquals(registeredView, requestedView))
                    continue;

                if (_aspect.UnitTeamPool.Get(entity).Value != UnitTeamId.Enemy ||
                    _aspect.UnitHealthPool.Get(entity).IsDead ||
                    IsMissingView(registeredView))
                {
                    return false;
                }

                targetEntity = entity;
                return true;
            }

            return false;
        }

        private static bool IsMissingView(IUnitView view)
        {
            if (ReferenceEquals(view, null))
                return true;

            return view is UnityEngine.Object unityObject && unityObject == null;
        }
    }
}
