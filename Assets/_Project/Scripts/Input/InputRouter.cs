using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using Viewer.Core;
using Viewer.Navigation;

namespace Viewer.InputRouting
{
    /// <summary>
    /// Chain of responsibility for pointer input: the open tool is asked first; if it doesn't consume
    /// the press, navigation gets the gesture. Whoever takes the press owns the gesture until release,
    /// so one press can never both place a measure point and move the view.
    /// Plain C#: ViewerBootstrap calls Tick() from its Update.
    /// </summary>
    public class InputRouter : IDisposable
    {
        private enum GestureOwner
        {
            None,
            Tool,
            Navigation
        }

        private readonly InputActionMap _map;
        private readonly InputAction _point;
        private readonly InputAction _press;
        private readonly InputAction _scroll;
        private readonly NavigationController _navigation;
        private readonly Func<ITool> _openTool;

        private GestureOwner _owner;
        private ITool _gestureTool;
        private Vector2 _lastPosition;

        /// <param name="openTool">Returns the open tool or null. Step 2 passes () => toolController.Current.</param>
        public InputRouter(InputActionAsset actions, NavigationController navigation, Func<ITool> openTool)
        {
            _map = actions.FindActionMap("Viewer", throwIfNotFound: true);
            _point = _map.FindAction("Point", throwIfNotFound: true);
            _press = _map.FindAction("Press", throwIfNotFound: true);
            _scroll = _map.FindAction("Scroll", throwIfNotFound: true);
            _navigation = navigation;
            _openTool = openTool;

            _map.Enable();
            _lastPosition = _point.ReadValue<Vector2>();
        }

        public void Tick()
        {
            var position = _point.ReadValue<Vector2>();
            var overUi = IsPointerOverUi();

            if (_press.WasPressedThisFrame())
            {
                // A press that lands on a button belongs to uGUI, not to the 3D view.
                if (!overUi) BeginGesture(position);
            }
            else if (_owner != GestureOwner.None && position != _lastPosition)
            {
                ContinueGesture(position);
            }

            // Not "else": a press and release can both happen in one frame.
            if (_press.WasReleasedThisFrame() && _owner != GestureOwner.None) EndGesture(position);

            if (_owner == GestureOwner.None && !_press.IsPressed() && !overUi && position != _lastPosition)
                _openTool()?.OnPointerMove(position);

            var scroll = _scroll.ReadValue<Vector2>().y;
            if (scroll != 0f && !overUi)
            {
                // Wheel units differ by platform (often 120 per notch on Windows, 1 elsewhere),
                // so use only the direction: one notch per frame with scroll input.
                _navigation.Zoom(position, Mathf.Sign(scroll));
            }

            _lastPosition = position;
        }

        public void Dispose()
        {
           _map.Disable(); 
        } 

        private void BeginGesture(Vector2 position)
        {
            var tool = _openTool();
            if (tool != null && tool.OnPointerDown(position))
            {
                _owner = GestureOwner.Tool;
                _gestureTool = tool; // remember it, in case the open tool changes before release
                return;
            }

            _owner = GestureOwner.Navigation;
            _navigation.BeginDrag(position);
        }

        private void ContinueGesture(Vector2 position)
        {
            if (_owner == GestureOwner.Tool) _gestureTool.OnPointerDrag(position);
            else _navigation.Drag(position - _lastPosition);
        }

        private void EndGesture(Vector2 position)
        {
            if (_owner == GestureOwner.Tool) _gestureTool.OnPointerUp(position);
            else _navigation.EndDrag();

            _owner = GestureOwner.None;
            _gestureTool = null;
        }

        private static bool IsPointerOverUi()
        {
            return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        }
    }
}
