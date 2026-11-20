
using System;
using Core.SaveLoad;
using Models.Interfaces;
using UniRx;
using Zenject;

namespace Models
{
    public sealed class BonusModel : IBonusModel
    {
        private const string StarBonusKey = "StarBonus";
        private const string HearthBonusKey = "HearthBonus";

        private readonly ISaveLoadDataHandler _saveLoadDataHandler;

        private readonly ReactiveCollection<Bonuses> _collectedBonuses = new();

        private int _pendingBonusesCount;

        public IReadOnlyReactiveCollection<Bonuses> CollectedBonuses
            => _collectedBonuses;

        public BonusModel(ISaveLoadDataHandler saveLoadDataHandler)
        {
            _saveLoadDataHandler = saveLoadDataHandler;
        }

        public void Initialize()
        {
            LoadBonuses(Bonuses.Star, StarBonusKey);
            LoadBonuses(Bonuses.Hearth, HearthBonusKey);
        }

        public void StartNewSession()
        {
            _collectedBonuses.Clear();
            _pendingBonusesCount = 0;

            SaveBonuses();
        }

        public void CollectBonus(Bonuses bonus)
        {
            _collectedBonuses.Add(bonus);
            _pendingBonusesCount++;
        }

        public void ConfirmPendingBonuses()
        {
            _pendingBonusesCount = 0;

            SaveBonuses();
        }

        public void RemovePendingBonuses()
        {
            for (int i = 0; i < _pendingBonusesCount; i++)
            {
                _collectedBonuses.RemoveAt(_collectedBonuses.Count - 1);
            }

            _pendingBonusesCount = 0;
        }

        private void LoadBonuses(Bonuses bonus, string key)
        {
            if (!_saveLoadDataHandler.TryLoadInt(key, out int count))
            {
                return;
            }

            count = Math.Max(0, count);

            for (int i = 0; i < count; i++)
            {
                _collectedBonuses.Add(bonus);
            }
        }

        private void SaveBonuses()
        {
            int starCount = 0;
            int hearthCount = 0;

            foreach (var bonus in _collectedBonuses)
            {
                if (bonus == Bonuses.Star)
                {
                    starCount++;
                }
                else if (bonus == Bonuses.Hearth)
                {
                    hearthCount++;
                }
            }

            _saveLoadDataHandler.SaveInt(StarBonusKey, starCount);
            _saveLoadDataHandler.SaveInt(HearthBonusKey, hearthCount);
        }
    }
}
