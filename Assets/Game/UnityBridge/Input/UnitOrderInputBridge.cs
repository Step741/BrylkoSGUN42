
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.AI;

using Game.Shared.Services;

namespace Game.UnityBridge.Input
{
    public sealed class UnitOrderInputBridge : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Camera mainCamera;

        [Header("Settings")]
        [SerializeField] private LayerMask groundLayer;
        [SerializeField] private float rayDistance = 1000f;
        [SerializeField] private float sampleDistance = 2f;

        private UnitMoveCommandService _commands;

        public void Initialize(UnitMoveCommandService commands)
        {
            _commands = commands;

            if (mainCamera == null)
                mainCamera = Camera.main;
        }

        private void Update()
        {
            if (_commands == null || mainCamera == null)
                return;

            Mouse mouse = Mouse.current;

            if (mouse == null ||
                !mouse.rightButton.wasPressedThisFrame)
                return;

            Ray ray = mainCamera.ScreenPointToRay(
                mouse.position.ReadValue());

            if (!Physics.Raycast(
                ray,
                out RaycastHit hit,
                rayDistance,
                groundLayer))
                return;

            if (!NavMesh.SamplePosition(
                hit.point,
                out NavMeshHit navHit,
                sampleDistance,
                NavMesh.AllAreas))
                return;

            _commands.RequestMove(navHit.position);
        }
    }
}
