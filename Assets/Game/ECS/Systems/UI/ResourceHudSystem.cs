using Leopotam.EcsProto;

using Game.ECS;
using Game.ECS.Aspects;
using Game.ECS.Components;
using Game.Shared.Contracts;

namespace Game.ECS.Systems.UI
{
    public sealed class ResourceHudSystem : IProtoInitSystem, IProtoRunSystem
    {
        private GameAspect _aspect;
        private IResourceHudPresenter _presenter;
        private ProtoIt _baseStorageEntities;

        private bool _hasLastValues;
        private int _lastWood;
        private int _lastStone;
        private int _lastFood;

        public void Init(IProtoSystems systems)
        {
            ProtoWorld world = systems.World();
            _aspect = (GameAspect)world.Aspect(typeof(GameAspect));
            _presenter = EcsServiceResolver.Get<IResourceHudPresenter>(systems.Services());

            _baseStorageEntities = new ProtoIt(
                new[] { typeof(ResourceBaseStorage) });
            _baseStorageEntities.Init(world);
        }

        public void Run()
        {
            int wood = 0;
            int stone = 0;
            int food = 0;
            bool hasBase = false;

            foreach (ProtoEntity entity in _baseStorageEntities)
            {
                ResourceBaseStorage storage =
                    _aspect.ResourceBaseStoragePool.Get(entity);

                wood += storage.Wood;
                stone += storage.Stone;
                food += storage.Food;
                hasBase = true;
            }

            if (!hasBase)
                return;

            if (_hasLastValues &&
                _lastWood == wood &&
                _lastStone == stone &&
                _lastFood == food)
            {
                return;
            }

            _lastWood = wood;
            _lastStone = stone;
            _lastFood = food;
            _hasLastValues = true;

            _presenter?.Present(wood, stone, food);
        }
    }
}
