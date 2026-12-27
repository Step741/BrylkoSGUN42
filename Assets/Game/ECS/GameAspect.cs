using Leopotam.EcsProto;
using Game.ECS.Components;

namespace Game.ECS.Aspects
{
    public sealed class GameAspect : IProtoAspect
    {
        private ProtoWorld _world;

        public ProtoPool<UnitViewId> UnitViewIdPool;
        public ProtoPool<UnitMovement> UnitMovementPool;
        public ProtoPool<UnitManualMoveOrder> UnitManualMoveOrderPool;
        public ProtoPool<FormationSlot> FormationSlotPool;
        public ProtoPool<Selected> SelectedPool;
        public ProtoPool<UnitViewLink> UnitViewLinkPool;
        public ProtoPool<UnitTeam> UnitTeamPool;
        public ProtoPool<UnitHealth> UnitHealthPool;
        public ProtoPool<UnitAnimationState> UnitAnimationStatePool;

        public ProtoPool<UnitCombatTarget> UnitCombatTargetPool;
        public ProtoPool<UnitDamageEvent> UnitDamageEventPool;
        public ProtoPool<UnitDeathState> UnitDeathStatePool;
        public ProtoPool<UnitAutoCombatSearchTimer> UnitAutoCombatSearchTimerPool;

        public ProtoPool<ResourceSource> ResourceSourcePool;
        public ProtoPool<ResourceSourceViewLink> ResourceSourceViewLinkPool;
        public ProtoPool<ResourceBaseStorage> ResourceBaseStoragePool;
        public ProtoPool<ResourceBaseViewLink> ResourceBaseViewLinkPool;
        public ProtoPool<WorkerResourceOrder> WorkerResourceOrderPool;
        public ProtoPool<WorkerCargo> WorkerCargoPool;
        public ProtoPool<WorkerMovingToSource> WorkerMovingToSourcePool;
        public ProtoPool<WorkerGathering> WorkerGatheringPool;
        public ProtoPool<WorkerMovingToBase> WorkerMovingToBasePool;
        public ProtoPool<WorkerReturningToSource> WorkerReturningToSourcePool;
        public ProtoPool<WorkerResourceArrivalEvent> WorkerResourceArrivalEventPool;
        public ProtoPool<UnitPatrolProgress> UnitPatrolProgressPool;

        public void Init(ProtoWorld world)
        {
            _world = world;
            world.AddAspect(this);

            UnitViewIdPool = new ProtoPool<UnitViewId>();
            UnitMovementPool = new ProtoPool<UnitMovement>();
            UnitManualMoveOrderPool = new ProtoPool<UnitManualMoveOrder>();
            FormationSlotPool = new ProtoPool<FormationSlot>();
            SelectedPool = new ProtoPool<Selected>();
            UnitViewLinkPool = new ProtoPool<UnitViewLink>();
            UnitTeamPool = new ProtoPool<UnitTeam>();
            UnitHealthPool = new ProtoPool<UnitHealth>();
            UnitAnimationStatePool = new ProtoPool<UnitAnimationState>();
            UnitCombatTargetPool = new ProtoPool<UnitCombatTarget>();
            UnitDamageEventPool = new ProtoPool<UnitDamageEvent>();
            UnitDeathStatePool = new ProtoPool<UnitDeathState>();
            UnitAutoCombatSearchTimerPool = new ProtoPool<UnitAutoCombatSearchTimer>();
            ResourceSourcePool = new ProtoPool<ResourceSource>();
            ResourceSourceViewLinkPool = new ProtoPool<ResourceSourceViewLink>();
            ResourceBaseStoragePool = new ProtoPool<ResourceBaseStorage>();
            ResourceBaseViewLinkPool = new ProtoPool<ResourceBaseViewLink>();
            WorkerResourceOrderPool = new ProtoPool<WorkerResourceOrder>();
            WorkerCargoPool = new ProtoPool<WorkerCargo>();
            WorkerMovingToSourcePool = new ProtoPool<WorkerMovingToSource>();
            WorkerGatheringPool = new ProtoPool<WorkerGathering>();
            WorkerMovingToBasePool = new ProtoPool<WorkerMovingToBase>();
            WorkerReturningToSourcePool = new ProtoPool<WorkerReturningToSource>();
            WorkerResourceArrivalEventPool = new ProtoPool<WorkerResourceArrivalEvent>();
            UnitPatrolProgressPool = new ProtoPool<UnitPatrolProgress>();

            world.AddPool(UnitViewIdPool);
            world.AddPool(UnitMovementPool);
            world.AddPool(UnitManualMoveOrderPool);
            world.AddPool(FormationSlotPool);
            world.AddPool(SelectedPool);
            world.AddPool(UnitViewLinkPool);
            world.AddPool(UnitTeamPool);
            world.AddPool(UnitHealthPool);
            world.AddPool(UnitAnimationStatePool);
            world.AddPool(UnitCombatTargetPool);
            world.AddPool(UnitDamageEventPool);
            world.AddPool(UnitDeathStatePool);
            world.AddPool(UnitAutoCombatSearchTimerPool);
            world.AddPool(ResourceSourcePool);
            world.AddPool(ResourceSourceViewLinkPool);
            world.AddPool(ResourceBaseStoragePool);
            world.AddPool(ResourceBaseViewLinkPool);
            world.AddPool(WorkerResourceOrderPool);
            world.AddPool(WorkerCargoPool);
            world.AddPool(WorkerMovingToSourcePool);
            world.AddPool(WorkerGatheringPool);
            world.AddPool(WorkerMovingToBasePool);
            world.AddPool(WorkerReturningToSourcePool);
            world.AddPool(WorkerResourceArrivalEventPool);
            world.AddPool(UnitPatrolProgressPool);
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
