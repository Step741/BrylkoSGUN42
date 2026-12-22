
using System.Collections.Generic;
using UnityEngine;

public class MovingGroupManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ObjectsMover objectsMover;
    [SerializeField] private Transform startPoint;

    [Header("Group Settings")]
    [SerializeField] private int groupSize = 50;
    [SerializeField] private float spawnRadius = 3f;
    [SerializeField] private float destinationRadius = 3f;

    private readonly List<MovingGroupAgent> agents =
        new List<MovingGroupAgent>();

    private int reachedAgents;

    public int ActiveAgents => agents.Count;
    public int ReachedAgents => reachedAgents;

    private void Start()
    {
        StartGroup();
    }

    public void StartGroup()
    {
        if (objectsMover == null || startPoint == null)
            return;

        if (agents.Count > 0)
            ReturnGroupToPool();

        reachedAgents = 0;

        for (int i = 0; i < groupSize; i++)
        {
            if (!Algorithms.TryGetRandomPointOnNavMesh(
                startPoint.position,
                spawnRadius,
                out Vector3 spawnPosition))
            {
                continue;
            }

            GameObject unit = objectsMover.GetObject(spawnPosition);

            if (unit == null)
                break;

            MovingGroupAgent groupAgent =
                unit.GetComponent<MovingGroupAgent>();

            if (groupAgent == null)
            {
                objectsMover.ReturnObject(unit);
                continue;
            }

            groupAgent.OnDestinationReached += HandleAgentReached;
            agents.Add(groupAgent);
        }
    }

    private void HandleAgentReached(MovingGroupAgent agent)
    {
        reachedAgents++;
    }

    public void StopGroup()
    {
        foreach (MovingGroupAgent agent in agents)
        {
            if (agent != null)
                agent.Stop();
        }
    }

    public void ReturnGroupToPool()
    {
        foreach (MovingGroupAgent agent in agents)
        {
            if (agent == null)
                continue;

            agent.OnDestinationReached -= HandleAgentReached;
            objectsMover.ReturnObject(agent.gameObject);
        }

        agents.Clear();
        reachedAgents = 0;
    }

    public void MoveGroupTo(Vector3 destination)
    {
        foreach (MovingGroupAgent agent in agents)
        {
            if (agent == null)
                continue;

            Vector3 agentDestination = destination;

            if (Algorithms.TryGetRandomPointOnNavMesh(
                destination,
                destinationRadius,
                out Vector3 randomPoint))
            {
                agentDestination = randomPoint;
            }

            agent.MoveTo(agentDestination);
        }
    }
}
