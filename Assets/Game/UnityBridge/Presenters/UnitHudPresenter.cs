using Game.Shared.Contracts;

namespace Game.UnityBridge.Presenters
{
    public sealed class UnitHudPresenter : IUnitHudPresenter
    {
        private readonly IUnitHud _view;

        public UnitHudPresenter(IUnitHud view)
        {
            _view = view;
        }

        public void PresentSelectedCount(int count)
        {
            _view?.UpdateSelectedCount(count);
        }

        public void PresentPoolCounts(
            int workerFree,
            int workerTotal,
            int soldierFree,
            int soldierTotal,
            int enemyFree,
            int enemyTotal)
        {
            _view?.UpdatePoolCounts(
                workerFree,
                workerTotal,
                soldierFree,
                soldierTotal,
                enemyFree,
                enemyTotal);
        }
    }
}
