using System.Collections.Generic;

namespace Game.Shared.Services
{
    public readonly struct UnitSpawnRequest
    {
        public int ViewId { get; }
        public int Count { get; }

        public UnitSpawnRequest(int viewId, int count)
        {
            ViewId = viewId;
            Count = count;
        }
    }

    public sealed class UnitCommandService
    {
        private readonly Queue<UnitSpawnRequest> _spawnRequests =
            new Queue<UnitSpawnRequest>();

        private bool _releaseAllRequested;
        private bool _releaseSelectedRequested;

        // A single key press still spawns one unit by default.
        public void RequestSpawn(int viewId)
        {
            RequestSpawn(viewId, 1);
        }

        // Supports an all-or-nothing reinforcement batch.
        public void RequestSpawn(int viewId, int count)
        {
            if (viewId < 0 || count <= 0)
                return;

            _spawnRequests.Enqueue(new UnitSpawnRequest(viewId, count));
        }

        public bool TryDequeueSpawn(out UnitSpawnRequest request)
        {
            if (_spawnRequests.Count > 0)
            {
                request = _spawnRequests.Dequeue();
                return true;
            }

            request = default;
            return false;
        }

        public void RequestReleaseAll()
        {
            _releaseAllRequested = true;
        }

        public bool ConsumeReleaseAll()
        {
            bool result = _releaseAllRequested;
            _releaseAllRequested = false;
            return result;
        }

        public void RequestReleaseSelected()
        {
            _releaseSelectedRequested = true;
        }

        public bool ConsumeReleaseSelected()
        {
            bool result = _releaseSelectedRequested;
            _releaseSelectedRequested = false;
            return result;
        }
    }
}
