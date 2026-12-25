using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class GroupClickController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private MovingGroupManager groupManager;

    [Header("Settings")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField, Min(0.1f)] private float sampleDistance = 3f;
    [SerializeField, Min(1f)] private float maxRayDistance = 1000f;

    private InputAction pointerPressAction;
    private InputAction pointerPositionAction;

    private void Awake()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    private void OnEnable()
    {
        pointerPressAction = new InputAction(
            "Pointer Press",
            InputActionType.Button
        );
        pointerPressAction.AddBinding("<Mouse>/leftButton");
        pointerPressAction.AddBinding("<Touchscreen>/primaryTouch/press");

        pointerPositionAction = new InputAction(
            "Pointer Position",
            InputActionType.Value,
            expectedControlType: "Vector2"
        );
        pointerPositionAction.AddBinding("<Mouse>/position");
        pointerPositionAction.AddBinding("<Touchscreen>/primaryTouch/position");

        pointerPressAction.Enable();
        pointerPositionAction.Enable();
    }

    private void OnDisable()
    {
        if (pointerPressAction != null)
        {
            pointerPressAction.Disable();
            pointerPressAction.Dispose();
            pointerPressAction = null;
        }

        if (pointerPositionAction != null)
        {
            pointerPositionAction.Disable();
            pointerPositionAction.Dispose();
            pointerPositionAction = null;
        }
    }

    private void Update()
    {
        if (mainCamera == null || groupManager == null)
            return;

        if (pointerPressAction == null || !pointerPressAction.WasPressedThisFrame())
            return;

        Vector2 pointerPosition = pointerPositionAction.ReadValue<Vector2>();
        Ray ray = mainCamera.ScreenPointToRay(pointerPosition);

        if (!Physics.Raycast(
            ray,
            out RaycastHit hit,
            maxRayDistance,
            groundLayer,
            QueryTriggerInteraction.Ignore))
        {
            return;
        }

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
