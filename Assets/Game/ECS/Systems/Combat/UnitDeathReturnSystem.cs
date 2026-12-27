using System.Collections.Generic;
using Leopotam.EcsProto;

using Game.ECS.Aspects;
using Game.ECS.Components;
using Game.Shared.Contracts;
using Game.Shared.Services;

namespace Game.ECS.Systems.Combat
{
    /// <summary>
    /// Returns a dead unit's view to its original pool after the configured
    /// Death animation duration. ECS entity deletion happens only after a
    /// successful return, preventing pool/entity desynchronization.
    /// </summary>
    public sealed class UnitDeathReturnSystem : IProtoInitSystem, IProtoRunSystem
    {
        private ProtoWorld _world;
        private GameAspect _aspect;
        private IUnitViewPool _viewPool;
        private IUnitViewRegistry _viewRegistry;
        private ProtoIt _deadUnits;

        private readonly List<ProtoEntity> _entitiesToReturn =
            new List<ProtoEntity>();

        public void Init(IProtoSystems systems)
        {
            _world = systems.World();
            _aspect = (GameAspect)_world.Aspect(typeof(GameAspect));

            Dictionary<System.Type, object> services = systems.Services();
            _viewPool = EcsServiceResolver.Get<IUnitViewPool>(services);
            _viewRegistry = EcsServiceResolver.Get<IUnitViewRegistry>(services);

            _deadUnits = new ProtoIt(new[]
            {
                typeof(UnitDeathState),
                typeof(UnitViewId),
                typeof(UnitViewLink)
            });
            _deadUnits.Init(_world);
        }

        public void Run()
        {
            float deltaTime = UnityEngine.Time.deltaTime;
            _entitiesToReturn.Clear();

            foreach (ProtoEntity entity in _deadUnits)
            {
                ref UnitDeathState death =
                    ref _aspect.UnitDeathStatePool.Get(entity);

                if (death.RemainingAnimationTime > 0f)
                {
                    death.RemainingAnimationTime -= deltaTime;
                    if (death.RemainingAnimationTime > 0f)
                        continue;
                }

                if (death.RetryTimer > 0f)
                {
                    death.RetryTimer -= deltaTime;
                    if (death.RetryTimer > 0f)
                        continue;
                }

                _entitiesToReturn.Add(entity);
            }

            foreach (ProtoEntity entity in _entitiesToReturn)
                ReturnDeadUnit(entity);
        }

        private void ReturnDeadUnit(ProtoEntity entity)
        {
            if (!_aspect.UnitViewIdPool.Has(entity) ||
                !_aspect.UnitViewLinkPool.Has(entity))
            {
                _world.DelEntity(entity);
                return;
            }

            int viewId = _aspect.UnitViewIdPool.Get(entity).Value;
            IUnitView view = _aspect.UnitViewLinkPool.Get(entity).View;

            if (IsMissingView(view))
            {
                _viewRegistry.Unregister(view);
                _world.DelEntity(entity);
                return;
            }

            if (!_viewPool.Return(viewId, view))
            {
                ref UnitDeathState death =
                    ref _aspect.UnitDeathStatePool.Get(entity);

                if (!death.ReturnFailureLogged)
                {
                    UnityEngine.Debug.LogError(
                        $"Could not return dead view ID {viewId} to its pool. " +
                        "The ECS entity was kept to avoid desynchronization.");
                    death.ReturnFailureLogged = true;
                }

                death.RetryTimer = 1f;
                return;
            }

            _viewRegistry.Unregister(view);
            _world.DelEntity(entity);
        }

        private static bool IsMissingView(IUnitView view)
        {
            if (ReferenceEquals(view, null))
                return true;

            return view is UnityEngine.Object unityObject && unityObject == null;
        }
    }
}
