
using TMPro;
using UnityEngine;
using Game.Shared.Contracts;

namespace Game.Views.UI
{
    public sealed class UnitHudView : MonoBehaviour, IUnitHud
    {
        [Header("Selection")]
        [SerializeField] private TMP_Text selectedCountText;

        [Header("Free Pool Views")]
        [SerializeField] private TMP_Text workerCountText;
        [SerializeField] private TMP_Text soldierCountText;
        [SerializeField] private TMP_Text enemyCountText;

        private int _lastSelected = -1;

        private int _lastWorkerFree = -1;
        private int _lastSoldierFree = -1;
        private int _lastEnemyFree = -1;

        private int _lastWorkerTotal = -1;
        private int _lastSoldierTotal = -1;
        private int _lastEnemyTotal = -1;

        public void UpdateSelectedCount(int count)
        {
            if (_lastSelected == count)
                return;

            _lastSelected = count;

            if (selectedCountText != null)
                selectedCountText.text = $"Выделено: {count}";
        }

        public void UpdatePoolCounts(
            int workerFree,
            int workerTotal,
            int soldierFree,
            int soldierTotal,
            int enemyFree,
            int enemyTotal)
        {
            if (_lastWorkerFree != workerFree ||
                _lastWorkerTotal != workerTotal)
            {
                _lastWorkerFree = workerFree;
                _lastWorkerTotal = workerTotal;

                if (workerCountText != null)
                {
                    workerCountText.text =
                        $"Рабочие: {workerFree}/{workerTotal}";
                }
            }

            if (_lastSoldierFree != soldierFree ||
                _lastSoldierTotal != soldierTotal)
            {
                _lastSoldierFree = soldierFree;
                _lastSoldierTotal = soldierTotal;

                if (soldierCountText != null)
                {
                    soldierCountText.text =
                        $"Солдаты: {soldierFree}/{soldierTotal}";
                }
            }

            if (_lastEnemyFree != enemyFree ||
                _lastEnemyTotal != enemyTotal)
            {
                _lastEnemyFree = enemyFree;
                _lastEnemyTotal = enemyTotal;

                if (enemyCountText != null)
                {
                    enemyCountText.text =
                        $"Враги: {enemyFree}/{enemyTotal}";
                }
            }
        }
    }
}
