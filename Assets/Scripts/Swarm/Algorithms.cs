using UnityEngine;
using UnityEngine.AI;

public static class Algorithms
{
    private const int DefaultRandomAttempts = 30;
    private const float DefaultNavMeshSampleDistance = 2f;
    private const float FormationSampleDistanceMultiplier = 0.45f;
    private const float MinimumFormationSampleDistance = 0.15f;
    private const float MinimumFormationSpacing = 0.1f;

    public static bool TryGetRandomPointOnNavMesh(
        Vector3 center,
        float radius,
        out Vector3 result,
        int attempts = DefaultRandomAttempts)
    {
        float safeRadius = Mathf.Max(0f, radius);

        for (int i = 0; i < attempts; i++)
        {
            Vector2 randomOffset = Random.insideUnitCircle * safeRadius;
            Vector3 randomPoint = center + new Vector3(
                randomOffset.x,
                0f,
                randomOffset.y
            );

            if (NavMesh.SamplePosition(
                randomPoint,
                out NavMeshHit hit,
                DefaultNavMeshSampleDistance,
                NavMesh.AllAreas))
            {
                result = hit.position;
                return true;
            }
        }

        result = Vector3.zero;
        return false;
    }

    public static bool TryGetFormationPoint(
        Vector3 center,
        int index,
        int total,
        float spacing,
        out Vector3 result)
    {
        result = Vector3.zero;

        if (total <= 0 || index < 0 || index >= total)
            return false;

        float safeSpacing = Mathf.Max(MinimumFormationSpacing, spacing);

        int columns = Mathf.CeilToInt(Mathf.Sqrt(total));
        int rows = Mathf.CeilToInt((float)total / columns);

        int row = index / columns;
        int rowStartIndex = row * columns;
        int itemsInRow = Mathf.Min(columns, total - rowStartIndex);
        int column = index - rowStartIndex;

        float offsetX = (column - (itemsInRow - 1) * 0.5f) * safeSpacing;
        float offsetZ = (row - (rows - 1) * 0.5f) * safeSpacing;

        Vector3 candidate = center + new Vector3(offsetX, 0f, offsetZ);
        float sampleDistance = Mathf.Max(
            MinimumFormationSampleDistance,
            safeSpacing * FormationSampleDistanceMultiplier
        );

        if (!NavMesh.SamplePosition(
            candidate,
            out NavMeshHit hit,
            sampleDistance,
            NavMesh.AllAreas))
        {
            return false;
        }

        result = hit.position;
        return true;
    }
}
