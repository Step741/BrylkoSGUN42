using System.Collections.Generic;
using Leopotam.EcsProto;
using UnityEngine;

using Game.ECS.Aspects;
using Game.ECS.Components;
using Game.Shared.Contracts;
using Game.Shared.Services;

namespace Game.ECS.Systems.Resources
{
    public sealed class ResourceWorldInitializationSystem : IProtoInitSystem, IProtoRunSystem
    {
        private GameAspect _aspect;
        private IResourceSceneRegistry _sceneRegistry;
        private bool _initialized;

        public void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();
            _aspect = (GameAspect)world.Aspect(typeof(GameAspect));

            Dictionary<System.Type, object> services = systems.Services();
            _sceneRegistry = EcsServiceResolver.Get<IResourceSceneRegistry>(services);

            InitializeSceneEntities(world);
        }

        public void Run()
        {
        }

        private void InitializeSceneEntities(ProtoWorld world)
        {
            if (_initialized)
                return;

            if (_sceneRegistry == null || _sceneRegistry.Base == null ||
                !_sceneRegistry.Base.IsActive)
            {
                return;
            }

            IReadOnlyList<IResourceSourceView> sources = _sceneRegistry.Sources;
            if (sources == null || sources.Count != 3)
            {
                return;
            }

            bool hasWood = false;
            bool hasStone = false;
            bool hasFood = false;

            for (int i = 0; i < sources.Count; i++)
            {
                IResourceSourceView source = sources[i];
                if (source == null || !source.IsActive || source.InitialAmount <= 0)
                {
                    return;
                }

                switch (source.Kind)
                {
                    case ResourceKind.Wood:
                        if (hasWood) { LogDuplicate(ResourceKind.Wood); return; }
                        hasWood = true;
                        break;
                    case ResourceKind.Stone:
                        if (hasStone) { LogDuplicate(ResourceKind.Stone); return; }
                        hasStone = true;
                        break;
                    case ResourceKind.Food:
                        if (hasFood) { LogDuplicate(ResourceKind.Food); return; }
                        hasFood = true;
                        break;
                    default:
                        return;
                }
            }

            if (!hasWood || !hasStone || !hasFood)
            {
                return;
            }

            for (int i = 0; i < sources.Count; i++)
            {
                IResourceSourceView source = sources[i];

                ref ResourceSource data =
                    ref _aspect.ResourceSourcePool.NewEntity(out ProtoEntity entity);
                data.Kind = source.Kind;
                data.RemainingAmount = source.InitialAmount;

                ref ResourceSourceViewLink viewLink =
                    ref _aspect.ResourceSourceViewLinkPool.Add(entity);
                viewLink.View = source;
            }

            ref ResourceBaseStorage storage =
                ref _aspect.ResourceBaseStoragePool.NewEntity(out ProtoEntity baseEntity);
            storage.Wood = 0;
            storage.Stone = 0;
            storage.Food = 0;

            ref ResourceBaseViewLink baseLink =
                ref _aspect.ResourceBaseViewLinkPool.Add(baseEntity);
            baseLink.View = _sceneRegistry.Base;

            _initialized = true;
        }

        private static void LogDuplicate(ResourceKind kind)
        {
        }
    }
}
