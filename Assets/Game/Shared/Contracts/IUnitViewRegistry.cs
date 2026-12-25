using System.Collections.Generic;

namespace Game.Shared.Contracts
{
    public interface IUnitViewRegistry
    {
        void Register(IUnitView view);
        void Unregister(IUnitView view);
        void CopyRegisteredViews(List<IUnitView> destination);
    }
}
