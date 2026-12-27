using UnityEngine;

namespace Game.Shared.Contracts
{
    /// <summary>
    /// Read-only scene view contract for the player's resource base.
    /// </summary>
    public interface IResourceBaseView
    {
        Vector3 Position { get; }
        bool IsActive { get; }
    }
}
