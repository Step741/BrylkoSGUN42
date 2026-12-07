
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ObjectsMover : MonoBehaviour
{
    [Header("Pool Settings")]
    [SerializeField] private GameObject unitPrefab;
    [SerializeField] private int poolSize = 100;

    private readonly Queue<GameObject> pool = new Queue<GameObject>();

    public int PoolCount => pool.Count;

    private void Awake()
    {
        CreatePool();
    }

    private void CreatePool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject unit = Instantiate(unitPrefab, transform);
            unit.SetActive(false);

            pool.Enqueue(unit);
        }
    }

    public GameObject GetObject(Vector3 position)
    {
        if (pool.Count == 0)
        {
            return null;
        }

        GameObject unit = pool.Dequeue();

        unit.transform.position = position;
        unit.transform.rotation = Quaternion.identity;

        unit.SetActive(true);

        NavMeshAgent agent = unit.GetComponent<NavMeshAgent>();

        if (agent != null && agent.isOnNavMesh)
        {
            agent.ResetPath();
            agent.isStopped = false;
        }

        return unit;
    }

    public void ReturnObject(GameObject unit)
    {
        if (unit == null)
            return;

        MoveAgent mover = unit.GetComponent<MoveAgent>();

        if (mover != null)
            mover.StopMovement();

        unit.SetActive(false);
        pool.Enqueue(unit);
    }
}
