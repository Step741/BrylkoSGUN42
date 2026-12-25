
using UnityEngine;
using UnityEngine.AI;
using Game.Shared.Contracts;

namespace Game.Views.Units
{
    public sealed class UnitView : MonoBehaviour, IUnitView
    {
        [Header("References")]
        [SerializeField] private NavMeshAgent navMeshAgent;
        [SerializeField] private Animator animator;
        [SerializeField] private GameObject selectionRing;

        [Header("Animation")]
        [SerializeField] private string movingParameter = "IsMoving";

        private int movingParameterHash;

        public bool IsOnNavMesh =>
            navMeshAgent != null &&
            navMeshAgent.isOnNavMesh;

        public bool IsPathPending =>
            navMeshAgent != null &&
            navMeshAgent.pathPending;

        public bool HasPath =>
            navMeshAgent != null &&
            navMeshAgent.hasPath;

        public float RemainingDistance =>
            navMeshAgent != null
                ? navMeshAgent.remainingDistance
                : 0f;

        public float StoppingDistance =>
            navMeshAgent != null
                ? navMeshAgent.stoppingDistance
                : 0f;

        public float VelocitySqrMagnitude =>
            navMeshAgent != null
                ? navMeshAgent.velocity.sqrMagnitude
                : 0f;

        public Vector3 Position => transform.position;

        public bool IsActive => gameObject.activeInHierarchy;

        private Renderer[] renderers;

        private void Awake()
        {
            if (navMeshAgent == null)
                navMeshAgent = GetComponent<NavMeshAgent>();

            if (animator == null)
                animator = GetComponentInChildren<Animator>();

            movingParameterHash =
                Animator.StringToHash(movingParameter);

            renderers = GetComponentsInChildren<Renderer>(true);
        }

        public void Activate(Vector3 position, Quaternion rotation)
        {
            transform.SetPositionAndRotation(position, rotation);

            gameObject.SetActive(true);

            SetSelected(false);
            SetMovingAnimation(false);

            if (navMeshAgent != null &&
                navMeshAgent.enabled &&
                navMeshAgent.isOnNavMesh)
            {
                navMeshAgent.ResetPath();
                navMeshAgent.isStopped = false;
            }
        }

        public void ReturnToPool()
        {
            if (navMeshAgent != null &&
                navMeshAgent.enabled &&
                navMeshAgent.isOnNavMesh)
            {
                navMeshAgent.isStopped = true;
                navMeshAgent.ResetPath();
            }

            SetSelected(false);
            SetMovingAnimation(false);

            gameObject.SetActive(false);
        }

        public bool SetDestination(Vector3 destination)
        {
            if (!IsOnNavMesh)
                return false;

            navMeshAgent.isStopped = false;

            return navMeshAgent.SetDestination(destination);
        }

        public void StopMovement()
        {
            if (navMeshAgent == null)
                return;

            if (navMeshAgent.isOnNavMesh)
            {
                navMeshAgent.isStopped = true;
                navMeshAgent.ResetPath();
            }
        }

        public void SetMovingAnimation(bool isMoving)
        {
            if (animator != null)
                animator.SetBool(movingParameterHash, isMoving);
        }

        public void SetSelected(bool selected)
        {
            if (selectionRing != null)
                selectionRing.SetActive(selected);
        }

        public void SetVisible(bool visible)
        {
            gameObject.SetActive(visible);
        }

        public bool TryGetScreenBounds(Camera camera, out Rect screenBounds)
        {
            screenBounds = default;

            if (camera == null || renderers == null)
                return false;

            Vector2 min = new Vector2(
                float.PositiveInfinity,
                float.PositiveInfinity);

            Vector2 max = new Vector2(
                float.NegativeInfinity,
                float.NegativeInfinity);

            bool hasVisiblePoint = false;

            foreach (Renderer renderer in renderers)
            {
                if (renderer == null ||
                    !renderer.enabled ||
                    !renderer.gameObject.activeInHierarchy)
                    continue;

                Bounds bounds = renderer.bounds;

                for (int x = 0; x <= 1; x++)
                {
                    for (int y = 0; y <= 1; y++)
                    {
                        for (int z = 0; z <= 1; z++)
                        {
                            Vector3 corner = bounds.min + Vector3.Scale(
                                bounds.size,
                                new Vector3(x, y, z));

                            Vector3 screenPoint =
                                camera.WorldToScreenPoint(corner);

                            if (screenPoint.z <= 0f)
                                continue;

                            min = Vector2.Min(min, screenPoint);
                            max = Vector2.Max(max, screenPoint);

                            hasVisiblePoint = true;
                        }
                    }
                }
            }

            if (!hasVisiblePoint)
                return false;

            screenBounds = Rect.MinMaxRect(
                min.x,
                min.y,
                max.x,
                max.y);

            return true;
        }

        public void SetSpeed(float speed)
        {
            if (navMeshAgent != null)
                navMeshAgent.speed = Mathf.Max(0f, speed);
        }

        public void ApplySeparation(Vector3 displacement)
        {
            if (!IsOnNavMesh || navMeshAgent == null)
                return;

            if (displacement.sqrMagnitude < 0.000001f)
                return;

            navMeshAgent.Move(displacement);
        }
    }
}
