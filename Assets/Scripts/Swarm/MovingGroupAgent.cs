using System;
using UnityEngine;

[RequireComponent(typeof(MoveAgent))]
public class MovingGroupAgent : MonoBehaviour
{
    private MoveAgent moveAgent;
    private bool destinationPending;

    public event Action<MovingGroupAgent> DestinationReached;

    private void Awake()
    {
        moveAgent = GetComponent<MoveAgent>();
    }

    private void OnEnable()
    {
        destinationPending = false;
    }

    private void OnDisable()
    {
        destinationPending = false;
    }

    public bool MoveTo(Vector3 destination)
    {
        if (moveAgent == null || !moveAgent.SetDestination(destination))
            return false;

        destinationPending = true;
        return true;
    }

    public bool CheckDestinationReached()
    {
        if (!destinationPending || moveAgent == null || !moveAgent.HasReachedDestination)
            return false;

        destinationPending = false;
        DestinationReached?.Invoke(this);
        return true;
    }

    public void Stop()
    {
        destinationPending = false;

        if (moveAgent != null)
            moveAgent.StopMovement();
    }
}
