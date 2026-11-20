
using Models.Interfaces;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Zenject;

namespace Presenters.Menu
{
    public sealed class MainMenuPresenter : MonoBehaviour
    {
        private const string GameSceneName = "Game";

        [SerializeField] private TMP_Text _scoreText;
        [SerializeField] private TMP_Text _starBonusText;
        [SerializeField] private TMP_Text _hearthBonusText;
        [SerializeField] private Button _startButton;

        private IGameScoreModel _gameScoreModel;
        private IBonusModel _bonusModel;

        [Inject]
        private void Construct(
            IGameScoreModel gameScoreModel,
            IBonusModel bonusModel)
        {
            _gameScoreModel = gameScoreModel;
            _bonusModel = bonusModel;
        }

        private void Start()
        {
            _scoreText.text = _gameScoreModel.BestScore.Value.ToString();

            UpdateBonusView();

            _startButton
                .OnClickAsObservable()
                .Subscribe(OnStartButtonClicked)
                .AddTo(this);
        }

        private void UpdateBonusView()
        {
            int starCount = 0;
            int hearthCount = 0;

            foreach (var bonus in _bonusModel.CollectedBonuses)
            {
                if (bonus == Models.Bonuses.Star)
                {
                    starCount++;
                }
                else if (bonus == Models.Bonuses.Hearth)
                {
                    hearthCount++;
                }
            }

            _starBonusText.text = starCount.ToString();
            _hearthBonusText.text = hearthCount.ToString();
        }

        private void OnStartButtonClicked(Unit obj)
        {
            SceneManager.LoadScene(GameSceneName);
        }
    }
}
