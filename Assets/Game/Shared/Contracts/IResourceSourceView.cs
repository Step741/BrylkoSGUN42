using UnityEngine;

namespace Game.Shared.Contracts
{
    /// <summary>
    /// Read-only scene view contract for a resource source.
    /// Shared contains no ECS or UnityBridge references.
    /// </summary>
    public interface IResourceSourceView
    {
        ResourceKind Kind { get; }
        int InitialAmount { get; }
        Vector3 Position { get; }
        bool IsActive { get; }
    }
}
