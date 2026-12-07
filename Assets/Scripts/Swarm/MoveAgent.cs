
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class MoveAgent : MonoBehaviour
{
    private NavMeshAgent agent;

    public bool IsMoving => agent != null && agent.hasPath && !agent.isStopped;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void OnEnable()
    {
        if (agent == null)
            return;

        agent.isStopped = false;
        agent.ResetPath();
    }

    public void SetDestination(Vector3 destination)
    {
        if (agent == null || !agent.isOnNavMesh)
            return;

        agent.isStopped = false;
        agent.SetDestination(destination);
    }

    public void StopMovement()
    {
        if (agent == null)
            return;

        agent.isStopped = true;
        agent.ResetPath();
    }

    public void SetSpeed(float speed)
    {
        if (agent != null)
            agent.speed = Mathf.Max(0f, speed);
    }
}
