using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

using Game.Shared.Contracts;
using Game.Shared.Services;
using Game.Views.Units;

namespace Game.UnityBridge.Input
{
    public sealed class UnitSelectionInputBridge : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Camera mainCamera;

        [Header("Settings")]
        [SerializeField] private LayerMask unitLayer;
        [SerializeField] private float rayDistance = 1000f;
        [SerializeField] private float dragThreshold = 10f;

        private UnitSelectionCommandService _commands;
        private IUnitViewRegistry _registry;

        private readonly List<IUnitView> _registeredViews = new List<IUnitView>();
        private readonly List<IUnitView> _selectionResults = new List<IUnitView>();

        private bool _isPointerDown;
        private Vector2 _dragStart;
        private Vector2 _pointerPosition;

        public void Initialize(
            UnitSelectionCommandService commands,
            IUnitViewRegistry registry)
        {
            _commands = commands;
            _registry = registry;
            if (mainCamera == null)
                mainCamera = Camera.main;
        }

        private void Update()
        {
            if (_commands == null || _registry == null || mainCamera == null)
                return;

            Pointer pointer = Pointer.current;
            if (pointer == null)
                return;

            if (pointer.press.wasPressedThisFrame)
            {
                _dragStart = pointer.position.ReadValue();
                _pointerPosition = _dragStart;
                _isPointerDown = true;
            }

            if (!_isPointerDown)
                return;

            _pointerPosition = pointer.position.ReadValue();

            if (pointer.press.wasReleasedThisFrame)
            {
                _isPointerDown = false;
                Rect selectionRect = CreateScreenRect(_dragStart, _pointerPosition);
                float dragSize = Mathf.Max(selectionRect.width, selectionRect.height);

                if (dragSize >= dragThreshold)
                    SelectUnitsInRect(selectionRect);
                else
                    SelectUnitAtPosition(_pointerPosition);
            }
        }

        private void SelectUnitAtPosition(Vector2 screenPosition)
        {
            _selectionResults.Clear();
            Ray ray = mainCamera.ScreenPointToRay(screenPosition);

            if (Physics.Raycast(ray, out RaycastHit hit, rayDistance, unitLayer))
            {
                IUnitView view = hit.collider.GetComponentInParent<UnitView>();
                if (view != null)
                    _selectionResults.Add(view);
            }

            _commands.RequestSelection(_selectionResults);
        }

        private void SelectUnitsInRect(Rect selectionRect)
        {
            _selectionResults.Clear();
            _registry.CopyRegisteredViews(_registeredViews);

            foreach (IUnitView view in _registeredViews)
            {
                if (view == null || !view.IsActive)
                    continue;

                if (view.TryGetScreenBounds(mainCamera, out Rect unitBounds) &&
                    selectionRect.Overlaps(unitBounds))
                    _selectionResults.Add(view);
            }

            _commands.RequestSelection(_selectionResults);
        }

        private static Rect CreateScreenRect(Vector2 start, Vector2 end)
        {
            return Rect.MinMaxRect(
                Mathf.Min(start.x, end.x), Mathf.Min(start.y, end.y),
                Mathf.Max(start.x, end.x), Mathf.Max(start.y, end.y));
        }

        private void OnGUI()
        {
            if (!_isPointerDown)
                return;

            Rect screenRect = CreateScreenRect(_dragStart, _pointerPosition);
            if (Mathf.Max(screenRect.width, screenRect.height) < dragThreshold)
                return;

            Rect guiRect = new Rect(
                screenRect.xMin,
                Screen.height - screenRect.yMax,
                screenRect.width,
                screenRect.height);

            Color previousColor = GUI.color;
            GUI.color = new Color(0.3f, 0.65f, 1f, 0.45f);
            GUI.Box(guiRect, GUIContent.none);
            GUI.color = previousColor;
        }
    }
}
