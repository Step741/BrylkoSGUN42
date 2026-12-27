namespace Game.Shared.Services
{
    public sealed class UnitPatrolCommandService
    {
        private bool _patrolRequested;
        private bool _cancelSelectedRequested;

        public void RequestPatrol()
        {
            _patrolRequested = true;
        }

        public bool ConsumePatrol()
        {
            bool requested = _patrolRequested;
            _patrolRequested = false;
            return requested;
        }

        public void RequestCancelSelected()
        {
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
