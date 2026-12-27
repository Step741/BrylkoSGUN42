using UnityEngine;
using Game.Shared.Contracts;

namespace Game.Views.Resources
{
    [DisallowMultipleComponent]
    public sealed class ResourceBaseView : MonoBehaviour, IResourceBaseView
    {
        public Vector3 Position => transform.position;
        public bool IsActive => isActiveAndEnabled && gameObject.activeInHierarchy;
    }
}
