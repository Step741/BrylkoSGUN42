
using UnityEngine;
using UnityEngine.AI;
using System;

[RequireComponent(typeof(MoveAgent))]
[RequireComponent(typeof(NavMeshAgent))]
public class MovingGroupAgent : MonoBehaviour
{
    private MoveAgent moveAgent;
    private NavMeshAgent navAgent;

    private bool destinationAssigned;
    private bool hasReachedDestination;

    public event Action<MovingGroupAgent> OnDestinationReached;

    public bool HasReachedDestination => hasReachedDestination;

    private void Awake()
    {
        moveAgent = GetComponent<MoveAgent>();
        navAgent = GetComponent<NavMeshAgent>();
    }

    private void OnEnable()
    {
        destinationAssigned = false;
        hasReachedDestination = false;
    }

    private void Update()
    {
        if (!destinationAssigned || hasReachedDestination)
            return;

        if (navAgent.pathPending)
            return;

        if (navAgent.pathStatus == NavMeshPathStatus.PathInvalid)
            return;

        if (navAgent.remainingDistance <= navAgent.stoppingDistance + 0.1f)
        {
            if (!navAgent.hasPath || navAgent.velocity.sqrMagnitude < 0.01f)
            {
                hasReachedDestination = true;
                destinationAssigned = false;

                OnDestinationReached?.Invoke(this);
            }
        }
    }

    public void MoveTo(Vector3 destination)
    {
        if (!navAgent.isOnNavMesh)
            return;

        hasReachedDestination = false;
        destinationAssigned = true;

        moveAgent.SetDestination(destination);
    }

    public void Stop()
    {
        destinationAssigned = false;
        moveAgent.StopMovement();
    }
}
