namespace Game.Shared.Contracts
{
    public interface IUnitHud
    {
        void UpdateSelectedCount(int count);

        void UpdatePoolCounts(
            int workerFree,
            int workerTotal,
            int soldierFree,
            int soldierTotal,
            int enemyFree,
            int enemyTotal);
    }
}
