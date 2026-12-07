
using UnityEngine;
using UnityEngine.AI;

public class GroupClickController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private MovingGroupManager groupManager;

    [Header("Settings")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float sampleDistance = 3f;

    private void Awake()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    private void Update()
    {
        if (!Input.GetMouseButtonDown(0))
            return;

        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        if (!Physics.Raycast(ray, out RaycastHit hit, 1000f, groundLayer))
            return;

        if (NavMesh.SamplePosition(
            hit.point,
            out NavMeshHit navHit,
            sampleDistance,
            NavMesh.AllAreas))
        {
            groupManager.MoveGroupTo(navHit.position);
        }
    }
}
