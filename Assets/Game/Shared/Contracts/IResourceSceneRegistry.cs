using System.Collections.Generic;

namespace Game.Shared.Contracts
{
    /// <summary>
    /// Supplies scene-authored resource views to ECS during world initialization.
    /// </summary>
    public interface IResourceSceneRegistry
    {
        IReadOnlyList<IResourceSourceView> Sources { get; }
        IResourceBaseView Base { get; }
    }
}
