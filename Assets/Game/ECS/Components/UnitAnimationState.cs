using Game.Shared.Contracts;

namespace Game.ECS.Components
{
    /// <summary>
    /// Current animation requested by gameplay systems and the last state
    /// successfully sent to the visual representation.
    /// </summary>
    public struct UnitAnimationState
    {
        public UnitAnimationId Current;
        public UnitAnimationId LastApplied;
        public bool HasApplied;
    }
}
