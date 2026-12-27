using Leopotam.EcsProto;
using Game.ECS.Aspects;
using Game.ECS.Components;
using Game.Shared.Contracts;

namespace Game.ECS.Systems.Units
{
    /// <summary>
    /// Applies ECS animation state changes to the corresponding unit views.
    /// The Animator is only touched when the ECS state actually changes.
    /// </summary>
    public sealed class UnitAnimationSystem : IProtoInitSystem, IProtoRunSystem
    {
        private GameAspect _aspect;
        private ProtoIt _units;

        public void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();
            _aspect = (GameAspect)world.Aspect(typeof(GameAspect));

            _units = new ProtoIt(new[]
            {
                typeof(UnitAnimationState),
                typeof(UnitViewLink)
            });

            _units.Init(world);
        }

        public void Run()
        {
            foreach (ProtoEntity entity in _units)
            {
                ref UnitAnimationState animation =
                    ref _aspect.UnitAnimationStatePool.Get(entity);

                if (animation.HasApplied &&
                    animation.LastApplied == animation.Current)
                    continue;

                IUnitView view =
                    _aspect.UnitViewLinkPool.Get(entity).View;

                if (IsMissingView(view))
                    continue;

                view.SetAnimationState(animation.Current);

                animation.LastApplied = animation.Current;
                animation.HasApplied = true;
            }
        }

        private static bool IsMissingView(IUnitView view)
        {
            if (ReferenceEquals(view, null))
                return true;

            return view is UnityEngine.Object unityObject && unityObject == null;
        }
    }
}
