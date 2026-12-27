using UnityEngine;

namespace Game.Shared.Contracts
{
    public interface IResourceBaseView
    {
        Vector3 Position { get; }
        Vector3 DropOffPosition { get; }
        bool IsActive { get; }
    }
}
