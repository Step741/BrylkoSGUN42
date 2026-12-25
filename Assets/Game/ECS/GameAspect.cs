using Leopotam.EcsProto;
using Game.ECS.Components;

namespace Game.ECS.Aspects
{
    public sealed class GameAspect : IProtoAspect
    {
        private ProtoWorld _world;

        public ProtoPool<UnitViewId> UnitViewIdPool;
        public ProtoPool<UnitMovement> UnitMovementPool;
        public ProtoPool<FormationSlot> FormationSlotPool;
        public ProtoPool<Selected> SelectedPool;
        public ProtoPool<UnitViewLink> UnitViewLinkPool;

        public void Init(ProtoWorld world)
        {
            _world = world;

            world.AddAspect(this);

            UnitViewIdPool = new ProtoPool<UnitViewId>();
            UnitMovementPool = new ProtoPool<UnitMovement>();
            FormationSlotPool = new ProtoPool<FormationSlot>();
            SelectedPool = new ProtoPool<Selected>();
            UnitViewLinkPool = new ProtoPool<UnitViewLink>();

            world.AddPool(UnitViewIdPool);
            world.AddPool(UnitMovementPool);
            world.AddPool(FormationSlotPool);
            world.AddPool(SelectedPool);
            world.AddPool(UnitViewLinkPool);
        }

        public void PostInit()
        {
        }

        public ProtoWorld World()
        {
            return _world;
        }
    }
}