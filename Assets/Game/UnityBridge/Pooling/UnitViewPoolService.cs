using System.Collections.Generic;
using UnityEngine;
using Game.Shared.Contracts;
using Game.Views.Units;

namespace Game.UnityBridge.Pooling
{
    public sealed class UnitViewPoolService : IUnitViewPool
    {
        private readonly Dictionary<int, Queue<UnitView>> _available =
            new Dictionary<int, Queue<UnitView>>();

        private readonly Dictionary<int, HashSet<UnitView>> _availableSets =
            new Dictionary<int, HashSet<UnitView>>();

        private readonly Dictionary<int, int> _totalCounts =
            new Dictionary<int, int>();

        private readonly Dictionary<UnitView, int> _ownerIds =
            new Dictionary<UnitView, int>();

        private bool _initialized;

        public bool Warmup(UnitViewCatalog catalog, Transform parent)
        {
            if (_initialized || catalog == null || catalog.Definitions == null || parent == null)
                return false;

            HashSet<int> usedIds = new HashSet<int>();
            int totalCount = 0;

            foreach (UnitViewDefinition definition in catalog.Definitions)
            {
                if (definition == null || definition.Prefab == null ||
                    definition.PrewarmCount <= 0 || !usedIds.Add(definition.ViewId))
                    return false;

                totalCount += definition.PrewarmCount;
            }

            if (totalCount < 20)
                return false;

            foreach (UnitViewDefinition definition in catalog.Definitions)
            {
                int viewId = definition.ViewId;
                Queue<UnitView> queue = new Queue<UnitView>();
                HashSet<UnitView> availableSet = new HashSet<UnitView>();

                for (int i = 0; i < definition.PrewarmCount; i++)
                {
                    UnitView view = Object.Instantiate(definition.Prefab, parent);
                    view.name = $"{definition.Prefab.name}_Pool_{i + 1:00}";
                    view.ReturnToPool();

                    queue.Enqueue(view);
                    availableSet.Add(view);
                    _ownerIds.Add(view, viewId);
                }

                _available.Add(viewId, queue);
                _availableSets.Add(viewId, availableSet);
                _totalCounts.Add(viewId, definition.PrewarmCount);
            }

            _initialized = true;
            return true;
        }

        public bool TryGet(
            int viewId,
            Vector3 position,
            Quaternion rotation,
            out IUnitView view)
        {
            view = null;

            if (!_available.TryGetValue(viewId, out Queue<UnitView> queue) || queue.Count == 0)
                return false;

            UnitView concreteView = queue.Dequeue();
            _availableSets[viewId].Remove(concreteView);
            concreteView.Activate(position, rotation);
            view = concreteView;
            return true;
        }

        public bool Return(int viewId, IUnitView view)
        {
            UnitView concreteView = view as UnitView;
            if (concreteView == null)
                return false;

            if (!_available.TryGetValue(viewId, out Queue<UnitView> queue))
                return false;

            if (!_ownerIds.TryGetValue(concreteView, out int ownerId) || ownerId != viewId)
                return false;

            if (!_availableSets[viewId].Add(concreteView))
                return false;

            concreteView.ReturnToPool();
            queue.Enqueue(concreteView);
            return true;
        }

        public int GetFreeCount(int viewId)
        {
            return _available.TryGetValue(viewId, out Queue<UnitView> queue)
                ? queue.Count : 0;
        }

        public int GetTotalCount(int viewId)
        {
            return _totalCounts.TryGetValue(viewId, out int count) ? count : 0;
        }

        public bool HasFreeCount(int viewId, int requiredCount)
        {
            return requiredCount >= 0 && GetFreeCount(viewId) >= requiredCount;
        }
    }
}
