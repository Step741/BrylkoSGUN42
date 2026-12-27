using System.Collections.Generic;
using Game.Shared.Contracts;

namespace Game.Shared.Services
{
    public sealed class ResourceGatherCommandService
    {
        private readonly Queue<IResourceSourceView> _gatherRequests =
            new Queue<IResourceSourceView>();
        private bool _cancelSelectedRequested;

        public void RequestGather(IResourceSourceView source)
        {
            if (ReferenceEquals(source, null))
                return;

            _gatherRequests.Enqueue(source);
        }

        public bool TryDequeueGather(out IResourceSourceView source)
        {
            if (_gatherRequests.Count > 0)
            {
                source = _gatherRequests.Dequeue();
                return true;
            }

            source = null;
            return false;
        }

        public void RequestCancelSelected()
        {
            _cancelSelectedRequested = true;
        }

        public bool ConsumeCancelSelected()
        {
            bool result = _cancelSelectedRequested;
            _cancelSelectedRequested = false;
            return result;
        }
    }
}
