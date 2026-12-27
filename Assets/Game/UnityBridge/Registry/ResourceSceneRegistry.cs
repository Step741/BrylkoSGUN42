using System.Collections.Generic;
using Game.Shared.Contracts;
using Game.Views.Resources;

namespace Game.UnityBridge.Registry
{
    public sealed class ResourceSceneRegistry : IResourceSceneRegistry
    {
        private readonly List<IResourceSourceView> _sources =
            new List<IResourceSourceView>();

        public IReadOnlyList<IResourceSourceView> Sources => _sources;
        public IResourceBaseView Base { get; }

        public ResourceSceneRegistry(
            ResourceSourceView[] sourceViews,
            ResourceBaseView baseView)
        {
            if (sourceViews != null)
            {
                foreach (ResourceSourceView source in sourceViews)
                {
                    if (source != null)
                        _sources.Add(source);
                }
            }

            Base = baseView;
        }
    }
}
