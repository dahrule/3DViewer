using UnityEngine;

namespace Viewer.Navigation
{
    /// <summary>
    /// Move tab: the camera slides in its own plane. The speed is set from the pivot's depth so that
    /// geometry at that depth follows the cursor pixel for pixel.
    /// </summary>
    public sealed class PanDrag : IDragBehaviour
    {
        private readonly CameraRig _camera;
        private readonly PivotService _pivot;
        private readonly ModelRoot _model;
        private float _unitsPerPixel;

        public PanDrag(CameraRig camera, PivotService pivot, ModelRoot model)
        {
            _camera = camera;
            _pivot = pivot;
            _model = model;
        }

        public void Begin(Vector2 screenPosition)
        {
            var depth = _camera.DepthOf(_pivot.Pivot);
            if (depth <= 0f) depth = Mathf.Max(_camera.DepthOf(_model.CalculateWorldBounds().center), 0.01f);

            // Fixed for the whole drag, so the speed doesn't change mid-gesture.
            _unitsPerPixel = _camera.WorldUnitsPerPixelAt(depth);
        }

        public void Drag(Vector2 screenDelta)
        {
            // The camera moves opposite to the mouse, so the model appears to follow it.
            // Screen Y grows upwards in the Input System, the same way as camera Up.
            var move = (_camera.Right * screenDelta.x + _camera.Up * screenDelta.y) * _unitsPerPixel;
            _camera.Translate(-move);
        }

        public void End() { }
    }
}
