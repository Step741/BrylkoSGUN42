
using UnityEngine;
using UnityEngine.AI;

public static class Algorithms
{
    public static bool TryGetRandomPointOnNavMesh(
        Vector3 center,
        float radius,
        out Vector3 result,
        int attempts = 30)
    {
        for (int i = 0; i < attempts; i++)
        {
            Vector2 randomOffset = Random.insideUnitCircle * radius;

            Vector3 randomPoint = center + new Vector3(
                randomOffset.x,
                0f,
                randomOffset.y
            );

            if (NavMesh.SamplePosition(
                randomPoint,
                out NavMeshHit hit,
                2f,
                NavMesh.AllAreas))
            {
                result = hit.position;
                return true;
            }
        }

        result = Vector3.zero;
        return false;
    }
}
