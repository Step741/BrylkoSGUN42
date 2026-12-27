using Leopotam.EcsProto;

namespace Game.ECS.Components
{
    public struct UnitDamageEvent
    {
        public ProtoEntity Target;
        public float Amount;
    }
}
