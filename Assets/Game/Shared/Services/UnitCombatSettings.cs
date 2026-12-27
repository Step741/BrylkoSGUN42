using UnityEngine;

namespace Game.Shared.Services
{
    /// <summary>
    /// Tunable values shared by the combat ECS systems.
    /// </summary>
    public sealed class UnitCombatSettings
    {
        public float AttackRange { get; }
        public float Damage { get; }
        public float AttackCooldown { get; }
        public float AttackAnimationDuration { get; }
        public float PursuitRefreshInterval { get; }
        public float NavMeshSampleDistance { get; }
        public float DeathAnimationDuration { get; }
        public float AutoSearchRadius { get; }
        public float AutoSearchInterval { get; }

        public UnitCombatSettings(
            float attackRange,
            float damage,
            float attackCooldown,
            float attackAnimationDuration,
            float pursuitRefreshInterval,
            float navMeshSampleDistance,
            float deathAnimationDuration,
            float autoSearchRadius,
            float autoSearchInterval)
        {
            AttackRange = Mathf.Max(0.1f, attackRange);
            Damage = Mathf.Max(0f, damage);
            AttackCooldown = Mathf.Max(0.1f, attackCooldown);
            AttackAnimationDuration = Mathf.Clamp(
                attackAnimationDuration,
                0.05f,
                AttackCooldown);
            PursuitRefreshInterval = Mathf.Max(0.05f, pursuitRefreshInterval);
            NavMeshSampleDistance = Mathf.Max(0.1f, navMeshSampleDistance);
            DeathAnimationDuration = Mathf.Max(0.1f, deathAnimationDuration);
            AutoSearchRadius = Mathf.Max(0.1f, autoSearchRadius);
            AutoSearchInterval = Mathf.Max(0.05f, autoSearchInterval);
        }
    }
}
