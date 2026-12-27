using TMPro;
using UnityEngine;

namespace Game.Views.UI
{
    public sealed class ResourceHudView : MonoBehaviour
    {
        [SerializeField] private TMP_Text woodAmountText;
        [SerializeField] private TMP_Text stoneAmountText;
        [SerializeField] private TMP_Text foodAmountText;

        private int _lastWood = int.MinValue;
        private int _lastStone = int.MinValue;
        private int _lastFood = int.MinValue;

        public void Display(int wood, int stone, int food)
        {
            if (_lastWood != wood)
            {
                _lastWood = wood;
                if (woodAmountText != null)
                    woodAmountText.text = $"Дерево: {wood}";
            }

            if (_lastStone != stone)
            {
                _lastStone = stone;
                if (stoneAmountText != null)
                    stoneAmountText.text = $"Камень: {stone}";
            }

            if (_lastFood != food)
            {
                _lastFood = food;
                if (foodAmountText != null)
                    foodAmountText.text = $"Еда: {food}";
            }
        }
    }
}
