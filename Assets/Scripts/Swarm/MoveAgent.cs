using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class MoveAgent : MonoBehaviour
{
    private const float ArrivalDistanceTolerance = 0.1f;
    private const float StoppedVelocitySqr = 0.01f;

    private NavMeshAgent agent;

    public bool HasReachedDestination
    {
        get
        {
            if (agent == null || !agent.enabled || !agent.isOnNavMesh)
                return false;

            if (agent.pathPending || agent.pathStatus == NavMeshPathStatus.PathInvalid)
                return false;

            float remainingDistance = agent.remainingDistance;

            if (float.IsInfinity(remainingDistance) || float.IsNaN(remainingDistance))
                return false;

            bool isCloseEnough =
                remainingDistance <= agent.stoppingDistance + ArrivalDistanceTolerance;

            bool hasStopped = !agent.hasPath ||
                              agent.velocity.sqrMagnitude <= StoppedVelocitySqr;

            return isCloseEnough && hasStopped;
        }
    }

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void OnEnable()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        if (agent == null)
            return;

        agent.isStopped = false;

        if (agent.isOnNavMesh)
            agent.ResetPath();
    }

    private void OnDisable()
    {
        StopMovement();
    }

    public bool SetDestination(Vector3 destination)
    {
        if (agent == null || !agent.enabled || !agent.isOnNavMesh)
            return false;

        agent.isStopped = false;
        return agent.SetDestination(destination);
    }

    public void StopMovement()
    {
        if (agent == null || !agent.enabled || !agent.isOnNavMesh)
            return;

        agent.isStopped = true;
        agent.ResetPath();
    }
}
