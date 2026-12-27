using Leopotam.EcsProto;

namespace Game.ECS.Components
{
    public struct UnitCombatTarget
    {
        public ProtoEntity Target;
        public float PathRefreshTimer;
        public float AttackCooldownRemaining;
        public float AttackAnimationRemaining;
    }
}
