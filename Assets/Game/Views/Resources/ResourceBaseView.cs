using UnityEngine;
using Game.Shared.Contracts;

namespace Game.Views.Resources
{
    [DisallowMultipleComponent]
    public sealed class ResourceBaseView : MonoBehaviour, IResourceBaseView
    {
        [SerializeField] private Transform dropOffPoint;

        public Vector3 Position => transform.position;
        public Vector3 DropOffPosition => dropOffPoint != null ? dropOffPoint.position : transform.position;
        public bool IsActive => isActiveAndEnabled && gameObject.activeInHierarchy;
    }
}
