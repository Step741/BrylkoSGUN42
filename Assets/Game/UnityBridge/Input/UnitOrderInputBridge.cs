using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.AI;

using Game.Shared.Services;
using Game.Views.Units;
using Game.Views.Resources;

namespace Game.UnityBridge.Input
{
    public sealed class UnitOrderInputBridge : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Camera mainCamera;

        [Header("Settings")]
        [SerializeField] private LayerMask unitLayer;
        [SerializeField] private LayerMask resourceLayer;
        [SerializeField] private LayerMask groundLayer;
        [SerializeField] private float rayDistance = 1000f;
        [SerializeField] private float sampleDistance = 2f;

        private UnitMoveCommandService _moveCommands;
        private UnitAttackCommandService _attackCommands;
        private ResourceGatherCommandService _resourceCommands;
        private UnitPatrolCommandService _patrolCommands;

        public void Initialize(
            UnitMoveCommandService moveCommands,
            UnitAttackCommandService attackCommands,
            ResourceGatherCommandService resourceCommands,
            UnitPatrolCommandService patrolCommands)
        {
            _moveCommands = moveCommands;
            _attackCommands = attackCommands;
            _resourceCommands = resourceCommands;
            _patrolCommands = patrolCommands;

            if (mainCamera == null)
                mainCamera = Camera.main;
        }

        private void Update()
        {
            if (_moveCommands == null ||
                _attackCommands == null ||
                _resourceCommands == null ||
                _patrolCommands == null ||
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
                    _patrolCommands.RequestCancelSelected();
                    _resourceCommands.RequestCancelSelected();
                    _attackCommands.RequestAttack(target);
                    return;
                }
            }

            if (Physics.Raycast(ray, out RaycastHit resourceHit, rayDistance, resourceLayer))
            {
                ResourceSourceView source =
                    resourceHit.collider.GetComponentInParent<ResourceSourceView>();

                if (source != null && source.IsActive)
                {
                    _patrolCommands.RequestCancelSelected();
                    _attackCommands.RequestCancelSelected();
                    _resourceCommands.RequestCancelSelected();
                    _resourceCommands.RequestGather(source);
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

            _patrolCommands.RequestCancelSelected();
            _attackCommands.RequestCancelSelected();
            _resourceCommands.RequestCancelSelected();
            _moveCommands.RequestMove(navHit.position);
        }
    }
}
