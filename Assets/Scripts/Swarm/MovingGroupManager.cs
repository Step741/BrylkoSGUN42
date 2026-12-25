
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class MovingGroupManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ObjectsMover objectsMover;
    [SerializeField] private Transform startPoint;

    [Header("Group Settings")]
    [SerializeField, Min(1)] private int groupSize = 50;
    [SerializeField, Min(0f)] private float spawnRadius = 3f;
    [SerializeField, Min(0.1f)] private float formationSpacing = 1.25f;

    private readonly List<MovingGroupAgent> agents = new List<MovingGroupAgent>();
    private int reachedAgents;
    private GUIStyle statusStyle;

    public int ActiveAgents => agents.Count;
    public int ReachedAgents => reachedAgents;

    private void Start()
    {
        StartGroup();
    }

    private void Update()
    {
        UpdateAgents();
        HandleKeyboardCommands();
    }

    private void UpdateAgents()
    {
        for (int i = 0; i < agents.Count; i++)
        {
            MovingGroupAgent agent = agents[i];

            if (agent != null)
                agent.CheckDestinationReached();
        }
    }

    private void HandleKeyboardCommands()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.gKey.wasPressedThisFrame)
            StartGroup();

        if (Keyboard.current.rKey.wasPressedThisFrame)
            ReturnGroupToPool();

        if (Keyboard.current.sKey.wasPressedThisFrame)
            StopGroup();
    }

    public void StartGroup()
    {
        if (objectsMover == null || startPoint == null)
            return;

        if (!objectsMover.IsConfigured)
            return;

        if (groupSize <= 0)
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
                ReturnGroupToPool();
                return;
            }

            MovingGroupAgent agent = objectsMover.GetObject(spawnPosition);

            if (agent == null)
            {
                ReturnGroupToPool();
                return;
            }

            agent.DestinationReached += HandleAgentDestinationReached;
            agents.Add(agent);
        }
    }

    private void HandleAgentDestinationReached(MovingGroupAgent agent)
    {
        reachedAgents++;
    }

    public void StopGroup()
    {
        for (int i = 0; i < agents.Count; i++)
        {
            if (agents[i] != null)
                agents[i].Stop();
        }
    }

    public void ReturnGroupToPool()
    {
        if (objectsMover == null)
            return;

        for (int i = 0; i < agents.Count; i++)
        {
            MovingGroupAgent agent = agents[i];

            if (agent == null)
                continue;

            agent.DestinationReached -= HandleAgentDestinationReached;
            objectsMover.ReturnObject(agent);
        }

        agents.Clear();
        reachedAgents = 0;
    }

    public void MoveGroupTo(Vector3 destination)
    {
        if (agents.Count == 0)
            return;

        reachedAgents = 0;

        for (int i = 0; i < agents.Count; i++)
        {
            MovingGroupAgent agent = agents[i];

            if (agent == null)
                continue;

            if (!Algorithms.TryGetFormationPoint(
                destination,
                i,
                agents.Count,
                formationSpacing,
                out Vector3 agentDestination))
            {
                continue;
            }

            agent.MoveTo(agentDestination);
        }
    }

    private void OnGUI()
    {
        if (objectsMover == null)
            return;

        if (statusStyle == null)
        {
            statusStyle = new GUIStyle(GUI.skin.label);
            statusStyle.fontSize = 14;
            statusStyle.normal.textColor = Color.white;
        }

        GUI.Box(new Rect(10f, 10f, 370f, 78f), GUIContent.none);
        GUI.Label(
            new Rect(20f, 15f, 350f, 20f),
            $"В группе: {ActiveAgents} | Свободно в пуле: {objectsMover.AvailableCount}",
            statusStyle
        );
        GUI.Label(
            new Rect(20f, 36f, 350f, 20f),
            $"Достигли цели: {ReachedAgents}/{ActiveAgents}",
            statusStyle
        );
        GUI.Label(
            new Rect(20f, 57f, 350f, 20f),
            "G — вызвать | R — распустить | S — остановить",
            statusStyle
        );
    }
}
