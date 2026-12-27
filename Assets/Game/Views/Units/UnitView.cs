using System.Collections.Generic;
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

        [Header("Animator States")]
        [Tooltip("Full Animator state path. Keep the Animator layer name as Base Layer.")]
        [SerializeField] private string idleStatePath = "Base Layer.Idle";
        [SerializeField] private string runStatePath = "Base Layer.Run";
        [SerializeField] private string attackStatePath = "Base Layer.Attack";
        [SerializeField] private string deathStatePath = "Base Layer.Death";
        [Min(0f)]
        [SerializeField] private float transitionDuration = 0.1f;

        private int idleStateHash;
        private int runStateHash;
        private int attackStateHash;
        private int deathStateHash;

        private bool hasCurrentAnimationState;
        private UnitAnimationId currentAnimationState;

        private bool missingAnimatorWarningShown;
        private readonly HashSet<int> missingStateWarnings = new HashSet<int>();

        private Renderer[] renderers;

        public bool IsOnNavMesh =>
            navMeshAgent != null &&
            navMeshAgent.enabled &&
            navMeshAgent.isOnNavMesh;

        public bool IsPathPending =>
            navMeshAgent != null &&
            navMeshAgent.enabled &&
            navMeshAgent.pathPending;

        public bool HasPath =>
            navMeshAgent != null &&
            navMeshAgent.enabled &&
            navMeshAgent.hasPath;

        public float RemainingDistance =>
            navMeshAgent != null && navMeshAgent.enabled && navMeshAgent.isOnNavMesh
                ? navMeshAgent.remainingDistance
                : 0f;

        public float StoppingDistance =>
            navMeshAgent != null
                ? navMeshAgent.stoppingDistance
                : 0f;

        public float VelocitySqrMagnitude =>
            navMeshAgent != null && navMeshAgent.enabled
                ? navMeshAgent.velocity.sqrMagnitude
                : 0f;

        public Vector3 Position => transform.position;

        public bool IsActive => gameObject.activeInHierarchy;

        private void Awake()
        {
            if (navMeshAgent == null)
                navMeshAgent = GetComponent<NavMeshAgent>();

            if (animator == null)
                animator = GetComponentInChildren<Animator>(true);

            idleStateHash = Animator.StringToHash(idleStatePath);
            runStateHash = Animator.StringToHash(runStatePath);
            attackStateHash = Animator.StringToHash(attackStatePath);
            deathStateHash = Animator.StringToHash(deathStatePath);

            renderers = GetComponentsInChildren<Renderer>(true);
        }

        public void Activate(Vector3 position, Quaternion rotation)
        {
            transform.SetPositionAndRotation(position, rotation);
            gameObject.SetActive(true);

            SetSelected(false);

            // Force Idle on every pool activation, even if the previous pooled
            // life ended during an Attack or Death animation.
            hasCurrentAnimationState = false;
            SetAnimationState(UnitAnimationId.Idle);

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
            SetAnimationState(UnitAnimationId.Idle);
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
            if (navMeshAgent == null || !navMeshAgent.enabled)
                return;

            if (navMeshAgent.isOnNavMesh)
            {
                navMeshAgent.isStopped = true;
                navMeshAgent.ResetPath();
            }
        }

        public void SetAnimationState(UnitAnimationId state)
        {
            if (hasCurrentAnimationState && currentAnimationState == state)
                return;

            if (animator == null || animator.runtimeAnimatorController == null)
            {
                if (!missingAnimatorWarningShown)
                {
                    Debug.LogWarning(
                        $"UnitView '{name}' has no Animator or Animator Controller. " +
                        "Animation states will not be played.", this);
                    missingAnimatorWarningShown = true;
                }
                return;
            }

            int stateHash = GetStateHash(state);
            if (stateHash == 0)
                return;

            if (!animator.HasState(0, stateHash))
            {
                if (missingStateWarnings.Add(stateHash))
                {
                    Debug.LogWarning(
                        $"Animator on '{name}' does not contain state path " +
                        $"'{GetStatePath(state)}'. Check the Animator Controller " +
                        "state names and layer name.", this);
                }
                return;
            }

            animator.CrossFadeInFixedTime(
                stateHash,
                Mathf.Max(0f, transitionDuration),
                0,
                0f);

            currentAnimationState = state;
            hasCurrentAnimationState = true;
        }

        public void SetMovingAnimation(bool isMoving)
        {
            SetAnimationState(isMoving
                ? UnitAnimationId.Run
                : UnitAnimationId.Idle);
        }

        private int GetStateHash(UnitAnimationId state)
        {
            switch (state)
            {
                case UnitAnimationId.Idle: return idleStateHash;
                case UnitAnimationId.Run: return runStateHash;
                case UnitAnimationId.Attack: return attackStateHash;
                case UnitAnimationId.Death: return deathStateHash;
                default: return 0;
            }
        }

        private string GetStatePath(UnitAnimationId state)
        {
            switch (state)
            {
                case UnitAnimationId.Idle: return idleStatePath;
                case UnitAnimationId.Run: return runStatePath;
                case UnitAnimationId.Attack: return attackStatePath;
                case UnitAnimationId.Death: return deathStatePath;
                default: return "<unknown>";
            }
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
