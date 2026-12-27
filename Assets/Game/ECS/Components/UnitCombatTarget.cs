using Leopotam.EcsProto;

namespace Game.ECS.Components
{
    /// <summary>
    /// Active manual attack order and its pursuit/attack timers.
    /// Attached to the attacking unit, not the target.
    /// </summary>
    public struct UnitCombatTarget
    {
        public ProtoEntity Target;
        public float PathRefreshTimer;
        public float AttackCooldownRemaining;
        public float AttackAnimationRemaining;
    }
}
