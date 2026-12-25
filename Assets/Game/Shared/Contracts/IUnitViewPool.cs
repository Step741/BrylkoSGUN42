using UnityEngine;

namespace Game.Shared.Contracts
{
    public interface IUnitViewPool
    {
        bool TryGet(
            int viewId,
            Vector3 position,
            Quaternion rotation,
            out IUnitView view);

        bool Return(int viewId, IUnitView view);

        int GetFreeCount(int viewId);
        int GetTotalCount(int viewId);
        bool HasFreeCount(int viewId, int requiredCount);
    }
}
