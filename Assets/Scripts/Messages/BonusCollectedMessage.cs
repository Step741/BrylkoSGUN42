
using Models;

namespace Messages
{
    public struct BonusCollectedMessage
    {
        public Bonuses Bonus { get; }

        public BonusCollectedMessage(Bonuses bonus)
        {
            Bonus = bonus;
        }
    }
}
