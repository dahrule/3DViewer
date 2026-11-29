using System;
using System.Collections.Generic;
using UnityEngine;

namespace Viewer.Navigation
{
    /// <summary>
    /// Receives the input no tool consumed. A left drag goes to the drag strategy for the current mode;
    /// the scroll wheel always zooms.
    /// </summary>
    public class NavigationController
    {
        private readonly IReadOnlyDictionary<NavMode, IDragBehaviour> _dragBehaviours;
        private readonly CameraRig _camera;
        private readonly ModelRoot _model;
        private readonly PivotService _pivot;
        private readonly NavigationSettings _settings;
        private readonly float _maxZoomDistance;
        private IDragBehaviour _activeDrag;

        public NavMode Mode { get; private set; }
        public event Action<NavMode> ModeChanged;

        public NavigationController(IReadOnlyDictionary<NavMode, IDragBehaviour> dragBehaviours, NavMode initialMode,
            CameraRig camera, ModelRoot model, PivotService pivot, NavigationSettings settings)
        {
            _dragBehaviours = dragBehaviours;
            Mode = initialMode;
            _camera = camera;
            _model = model;
            _pivot = pivot;
            _settings = settings;
            _maxZoomDistance = model.StartBounds.extents.magnitude * settings.maxZoomDistanceFactor;
        }

        public void SetMode(NavMode mode)
        {
            if (mode == Mode) return;

            EndDrag(); // a mode switch mid-drag would otherwise leave the old strategy half-finished
            Mode = mode;
            ModeChanged?.Invoke(mode);
        }

        public void BeginDrag(Vector2 screenPosition)
        {
            // The strategy is chosen once per drag, so it can't change between Begin and End.
            _activeDrag = _dragBehaviours[Mode];
            _activeDrag.Begin(screenPosition);
        }

        public void Drag(Vector2 screenDelta) => _activeDrag?.Drag(screenDelta);

        public void EndDrag()
        {
            _activeDrag?.End();
            _activeDrag = null;
        }

        /// <param name="notches">Positive zooms in, negative zooms out.</param>
        public void Zoom(Vector2 screenPosition, float notches)
        {
            var ray = _camera.ScreenRay(screenPosition);

            Vector3 target;
            if (_model.Raycast(ray, out var hit))
            {
                // Zoom toward the point under the cursor; it stays under the cursor because we move along its ray.
                target = hit.point;
            }
            else
            {
                // Nothing under the cursor: zoom straight ahead, toward the pivot's depth.
                var depth = Mathf.Max(_camera.DepthOf(_pivot.Pivot), _settings.minZoomDistance * 4f);
                target = _camera.Position + _camera.Forward * depth;
            }

            // (1 - step)^n: each notch covers the same fraction of the remaining distance, and zooming
            // out by n notches exactly undoes zooming in by n.
            var distanceScale = Mathf.Pow(1f - _settings.zoomStep, notches);
            _camera.DollyTowards(target, distanceScale, _settings.minZoomDistance, _maxZoomDistance);
        }

        /// <summary>
        /// Turns the model by a fixed angle around the automatic pivot (the quick-rotate buttons).
        /// Uses the same pivot rule as a rotate drag, so the model turns around what the user is looking at.
        /// </summary>
        public void RotateModelBy(Vector3 axis, float degrees)
        {
            _pivot.Recompute();
            _model.RotateAround(_pivot.Pivot, axis, degrees);
        }
    }
}
