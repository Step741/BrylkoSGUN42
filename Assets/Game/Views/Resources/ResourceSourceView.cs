using UnityEngine;
using Game.Shared.Contracts;

namespace Game.Views.Resources
{
    [DisallowMultipleComponent]
    public sealed class ResourceSourceView : MonoBehaviour, IResourceSourceView
    {
        [SerializeField] private ResourceKind kind;
        [Min(1)]
        [SerializeField] private int initialAmount = 100;

        public ResourceKind Kind => kind;
        public int InitialAmount => Mathf.Max(0, initialAmount);
        public Vector3 Position => transform.position;
        public bool IsActive => isActiveAndEnabled && gameObject.activeInHierarchy;

        private void OnValidate()
        {
            initialAmount = Mathf.Max(1, initialAmount);
        }
    }
}
