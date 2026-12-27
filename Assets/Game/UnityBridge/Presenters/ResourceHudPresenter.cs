using Game.Shared.Contracts;
using Game.Views.UI;

namespace Game.UnityBridge.Presenters
{
    public sealed class ResourceHudPresenter : IResourceHudPresenter
    {
        private readonly ResourceHudView _view;

        public ResourceHudPresenter(ResourceHudView view)
        {
            _view = view;
        }

        public void Present(int wood, int stone, int food)
        {
            if (_view == null)
                return;

            _view.Display(wood, stone, food);
        }
    }
}
