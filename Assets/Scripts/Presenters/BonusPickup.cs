
using Models;
using Messages;
using UniRx;
using UnityEngine;

namespace Presenters
{
    public sealed class BonusPickup : MonoBehaviour
    {
        private Bonuses _bonus;
        private IMessageBroker _messageBroker;
        private bool _isCollected;

        public void Initialize(Bonuses bonus, IMessageBroker messageBroker)
        {
            _bonus = bonus;
            _messageBroker = messageBroker;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_isCollected || !other.CompareTag("Player"))
            {
                return;
            }

            _isCollected = true;

            _messageBroker.Publish(
                new BonusCollectedMessage(_bonus));

            Destroy(gameObject);
        }
    }
}
