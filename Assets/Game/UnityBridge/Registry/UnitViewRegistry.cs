using System.Collections.Generic;
using Game.Shared.Contracts;

namespace Game.UnityBridge.Registry
{
    public sealed class UnitViewRegistry : IUnitViewRegistry
    {
        private readonly HashSet<IUnitView> _registered = new HashSet<IUnitView>();

        public void Register(IUnitView view)
        {
            if (view != null)
                _registered.Add(view);
        }

        public void Unregister(IUnitView view)
        {
            if (view != null)
                _registered.Remove(view);
        }

        public void CopyRegisteredViews(List<IUnitView> destination)
        {
            destination.Clear();
            foreach (IUnitView view in _registered)
            {
                if (view != null && view.IsActive)
                    destination.Add(view);
            }
        }
    }
}
