using Leopotam.EcsProto;

namespace Game.ECS.Components
{
    public struct WorkerResourceOrder
    {
        public ProtoEntity SourceEntity;
        public ProtoEntity BaseEntity;
        public int CarriedAmount;
    }
}
