
using System;
using System.Collections.Generic;
using Messages;
using Models;
using Models.Interfaces;
using UniRx;
using UnityEngine;
using Zenject;

namespace Presenters
{
    public sealed class BonusGeneratorPresenter : IInitializable, IDisposable
    {
        private const int MinBonusCount = 1;
        private const int MaxBonusCount = 3;
        private const float SpawnMargin = 0.35f;

        private readonly IBuildingModel _buildingModel;
        private readonly IBonusModel _bonusModel;
        private readonly IMessageBroker _messageBroker;

        private readonly GameObject _starBonusPrefab;
        private readonly GameObject _hearthBonusPrefab;

        private readonly CompositeDisposable _compositeDisposable = new();
        private readonly List<GameObject> _spawnedBonuses = new();

        public BonusGeneratorPresenter(
            IBuildingModel buildingModel,
            IBonusModel bonusModel,
            IMessageBroker messageBroker,
            [Inject(Id = "StarBonus")] GameObject starBonusPrefab,
            [Inject(Id = "HearthBonus")] GameObject hearthBonusPrefab)
        {
            _buildingModel = buildingModel;
            _bonusModel = bonusModel;
            _messageBroker = messageBroker;

            _starBonusPrefab = starBonusPrefab;
            _hearthBonusPrefab = hearthBonusPrefab;
        }

        public void Initialize()
        {
            _messageBroker
                .Receive<PlatformTransitionCompletedMessage>()
                .Subscribe(_ => SpawnBonuses())
                .AddTo(_compositeDisposable);

            _messageBroker
                .Receive<BonusCollectedMessage>()
                .Subscribe(OnBonusCollected)
                .AddTo(_compositeDisposable);

            _messageBroker
                .Receive<MoveSuccessfulMessage>()
                .Subscribe(_ => _bonusModel.ConfirmPendingBonuses())
                .AddTo(_compositeDisposable);

            _messageBroker
                .Receive<MoveFailedMessage>()
                .Subscribe(_ =>
                {
                    _bonusModel.RemovePendingBonuses();
                    ClearSpawnedBonuses();
                })
                .AddTo(_compositeDisposable);
        }

        private void SpawnBonuses()
        {
            ClearSpawnedBonuses();

            var spawnRange = _buildingModel.GetBonusSpawnRange();

            float minX = spawnRange.min + SpawnMargin;
            float maxX = spawnRange.max - SpawnMargin;

            if (maxX <= minX)
            {
                return;
            }

            int bonusCount = UnityEngine.Random.Range(
                MinBonusCount,
                MaxBonusCount + 1);

            float spawnY = _buildingModel.GetPositionForPlayer(true).y;

            for (int i = 0; i < bonusCount; i++)
            {
                float spawnX = UnityEngine.Random.Range(minX, maxX);

                Bonuses bonus = UnityEngine.Random.value < 0.5f
                    ? Bonuses.Star
                    : Bonuses.Hearth;

                GameObject prefab = bonus == Bonuses.Star
                    ? _starBonusPrefab
                    : _hearthBonusPrefab;

                GameObject bonusObject = UnityEngine.Object.Instantiate(
                    prefab,
                    new Vector3(spawnX, spawnY, 0),
                    Quaternion.identity);

                BonusPickup pickup = bonusObject.GetComponent<BonusPickup>();

                if (pickup == null)
                {
                    UnityEngine.Object.Destroy(bonusObject);
                    continue;
                }

                pickup.Initialize(bonus, _messageBroker);

                _spawnedBonuses.Add(bonusObject);
            }
        }

        private void OnBonusCollected(BonusCollectedMessage message)
        {
            _bonusModel.CollectBonus(message.Bonus);
        }

        private void ClearSpawnedBonuses()
        {
            foreach (var bonus in _spawnedBonuses)
            {
                if (bonus != null)
                {
                    UnityEngine.Object.Destroy(bonus);
                }
            }

            _spawnedBonuses.Clear();
        }

        public void Dispose()
        {
            _compositeDisposable.Dispose();
            ClearSpawnedBonuses();
        }
    }
}
