using Game.Shared.Contracts;

namespace Game.Shared.Services
{
    public sealed class UnitAttackCommandService
    {
        private IUnitView _requestedTarget;
        private bool _hasAttackRequest;
        private bool _cancelSelectedRequested;

        public void RequestAttack(IUnitView target)
        {
            if (ReferenceEquals(target, null))
                return;

            _requestedTarget = target;
            _hasAttackRequest = true;
            _cancelSelectedRequested = false;
        }

        public bool TryConsumeAttack(out IUnitView target)
        {
            target = _requestedTarget;
            bool hasRequest = _hasAttackRequest;

            _requestedTarget = null;
            _hasAttackRequest = false;

            return hasRequest;
        }

        public void RequestCancelSelected()
        {
            _requestedTarget = null;
            _hasAttackRequest = false;
            _cancelSelectedRequested = true;
        }

        public bool ConsumeCancelSelected()
        {
            bool requested = _cancelSelectedRequested;
            _cancelSelectedRequested = false;
            return requested;
        }
    }
}
