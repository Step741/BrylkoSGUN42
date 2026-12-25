using System.Collections.Generic;
using Game.Shared.Contracts;

namespace Game.Shared.Services
{
    public sealed class UnitSelectionCommandService
    {
        private readonly List<IUnitView> _pendingViews = new List<IUnitView>();
        private bool _hasRequest;

        public void RequestSelection(IReadOnlyList<IUnitView> targets)
        {
            _pendingViews.Clear();

            if (targets != null)
            {
                for (int i = 0; i < targets.Count; i++)
                {
                    IUnitView target = targets[i];
                    if (target != null)
                        _pendingViews.Add(target);
                }
            }

            _hasRequest = true;
        }

        public bool TryConsume(List<IUnitView> destination)
        {
            if (!_hasRequest)
                return false;

            destination.Clear();
            destination.AddRange(_pendingViews);
            _pendingViews.Clear();
            _hasRequest = false;
            return true;
        }
    }
}
