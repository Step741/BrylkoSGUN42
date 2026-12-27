using Leopotam.EcsProto;

namespace Game.ECS.Components
{
    /// <summary>
    /// One-shot damage message. UnitDamageApplySystem is its sole consumer
    /// and deletes the event entity after processing it.
    /// </summary>
    public struct UnitDamageEvent
    {
        public ProtoEntity Target;
        public float Amount;
    }
}
