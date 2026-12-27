using Game.Shared.Contracts;

namespace Game.ECS.Components
{
    public struct UnitAnimationState
    {
        public UnitAnimationId Current;
        public UnitAnimationId LastApplied;
        public bool HasApplied;
    }
}
