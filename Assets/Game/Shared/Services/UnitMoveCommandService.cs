using UnityEngine;

namespace Game.Shared.Services
{
    public sealed class UnitMoveCommandService
    {
        private Vector3 _destination;
        private bool _hasRequest;

        public void RequestMove(Vector3 destination)
        {
            _destination = destination;
            _hasRequest = true;
        }

        public bool TryConsume(out Vector3 destination)
        {
            if (!_hasRequest)
            {
                destination = Vector3.zero;
                return false;
            }

            destination = _destination;
            _hasRequest = false;
            return true;
        }
    }
}
