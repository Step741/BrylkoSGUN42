
using Models;
using UniRx;
using Zenject;

namespace Models.Interfaces
{
    public interface IBonusModel : IInitializable
    {
        IReadOnlyReactiveCollection<Bonuses> CollectedBonuses { get; }

        void StartNewSession();

        void CollectBonus(Bonuses bonus);

        void ConfirmPendingBonuses();

        void RemovePendingBonuses();
    }
}
