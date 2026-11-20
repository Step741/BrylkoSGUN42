
using Models;
using Models.Interfaces;
using TMPro;
using UniRx;
using UnityEngine;
using Zenject;

namespace Presenters
{
    public sealed class BonusUIPresenter : MonoBehaviour
    {
        [SerializeField] private TMP_Text _starBonusText;
        [SerializeField] private TMP_Text _hearthBonusText;

        private IBonusModel _bonusModel;

        [Inject]
        private void Construct(IBonusModel bonusModel)
        {
            _bonusModel = bonusModel;

            _bonusModel.CollectedBonuses
                .ObserveAdd()
                .Subscribe(_ => UpdateView())
                .AddTo(this);

            _bonusModel.CollectedBonuses
                .ObserveRemove()
                .Subscribe(_ => UpdateView())
                .AddTo(this);

            _bonusModel.CollectedBonuses
                .ObserveReset()
                .Subscribe(_ => UpdateView())
                .AddTo(this);

            UpdateView();
        }

        private void UpdateView()
        {
            int starCount = 0;
            int hearthCount = 0;

            foreach (var bonus in _bonusModel.CollectedBonuses)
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

            _starBonusText.text = starCount.ToString();
            _hearthBonusText.text = hearthCount.ToString();
        }
    }
}
