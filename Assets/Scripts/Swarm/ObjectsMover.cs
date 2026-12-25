using System.Collections.Generic;
using UnityEngine;

public class ObjectsMover : MonoBehaviour
{
    [Header("Pool Settings")]
    [SerializeField] private MovingGroupAgent unitPrefab;
    [SerializeField, Min(0)] private int initialPoolSize = 50;

    private readonly Queue<MovingGroupAgent> pool =
        new Queue<MovingGroupAgent>();

    private readonly HashSet<MovingGroupAgent> availableUnits =
        new HashSet<MovingGroupAgent>();

    private readonly HashSet<MovingGroupAgent> createdUnits =
        new HashSet<MovingGroupAgent>();

    public int AvailableCount => pool.Count;
    public bool IsConfigured => unitPrefab != null;

    private void Awake()
    {
        if (unitPrefab == null)
            return;

        for (int i = 0; i < initialPoolSize; i++)
            AddNewUnitToPool();
    }

    private MovingGroupAgent CreateUnit()
    {
        if (unitPrefab == null)
            return null;

        MovingGroupAgent unit = Instantiate(unitPrefab, transform);
        unit.gameObject.SetActive(false);
        createdUnits.Add(unit);

        return unit;
    }

    private void AddNewUnitToPool()
    {
        MovingGroupAgent unit = CreateUnit();

        if (unit == null)
            return;

        pool.Enqueue(unit);
        availableUnits.Add(unit);
    }

    public MovingGroupAgent GetObject(Vector3 position)
    {
        if (unitPrefab == null)
            return null;

        if (pool.Count == 0)
            AddNewUnitToPool();

        if (pool.Count == 0)
            return null;

        MovingGroupAgent unit = pool.Dequeue();
        availableUnits.Remove(unit);

        unit.transform.SetPositionAndRotation(position, Quaternion.identity);
        unit.gameObject.SetActive(true);

        return unit;
    }

    public void ReturnObject(MovingGroupAgent unit)
    {
        if (unit == null || !createdUnits.Contains(unit))
            return;

        if (availableUnits.Contains(unit))
            return;

        unit.gameObject.SetActive(false);
        pool.Enqueue(unit);
        availableUnits.Add(unit);
    }
}
