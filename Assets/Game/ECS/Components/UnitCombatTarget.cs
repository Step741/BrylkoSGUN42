using Leopotam.EcsProto;

namespace Game.ECS.Components
{
    /// <summary>
    /// Current combat target and pursuit/attack timers.
    /// The target can be assigned by a manual player order or by auto-combat.
    /// Presence of this component means the unit already has a combat target.
    /// </summary>
    public struct UnitCombatTarget
    {
        public ProtoEntity Target;
        public float PathRefreshTimer;
        public float AttackCooldownRemaining;
        public float AttackAnimationRemaining;
    }
}
