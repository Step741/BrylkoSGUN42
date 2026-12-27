using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.AI;

using Game.Shared.Services;
using Game.Views.Units;

namespace Game.UnityBridge.Input
{
    public sealed class UnitOrderInputBridge : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Camera mainCamera;

        [Header("Settings")]
        [SerializeField] private LayerMask unitLayer;
        [SerializeField] private LayerMask groundLayer;
        [SerializeField] private float rayDistance = 1000f;
        [SerializeField] private float sampleDistance = 2f;

        private UnitMoveCommandService _moveCommands;
        private UnitAttackCommandService _attackCommands;

        public void Initialize(
            UnitMoveCommandService moveCommands,
            UnitAttackCommandService attackCommands)
        {
            _moveCommands = moveCommands;
            _attackCommands = attackCommands;

            if (mainCamera == null)
                mainCamera = Camera.main;
        }

        private void Update()
        {
            if (_moveCommands == null ||
                _attackCommands == null ||
                mainCamera == null)
            {
                return;
            }

            Mouse mouse = Mouse.current;
            if (mouse == null || !mouse.rightButton.wasPressedThisFrame)
                return;

            Ray ray = mainCamera.ScreenPointToRay(mouse.position.ReadValue());

            if (Physics.Raycast(ray, out RaycastHit unitHit, rayDistance, unitLayer))
            {
                UnitView target = unitHit.collider.GetComponentInParent<UnitView>();
                if (target != null && target.IsActive)
                {
                    _attackCommands.RequestAttack(target);
                    return;
                }
            }

            if (!Physics.Raycast(ray, out RaycastHit groundHit, rayDistance, groundLayer))
                return;

            if (!NavMesh.SamplePosition(
                groundHit.point,
                out NavMeshHit navHit,
                sampleDistance,
                NavMesh.AllAreas))
            {
                return;
            }

            _attackCommands.RequestCancelSelected();
            _moveCommands.RequestMove(navHit.position);
        }
    }
}
