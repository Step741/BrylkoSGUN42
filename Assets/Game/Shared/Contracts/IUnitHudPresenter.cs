namespace Game.Shared.Contracts
{
    public interface IUnitHudPresenter
    {
        void PresentSelectedCount(int count);

        void PresentPoolCounts(
            int workerFree,
            int workerTotal,
            int soldierFree,
            int soldierTotal,
            int enemyFree,
            int enemyTotal);
    }
}
