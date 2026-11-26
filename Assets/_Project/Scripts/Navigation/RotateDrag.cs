using UnityEngine;

namespace Viewer.Navigation
{
    /// <summary>
    /// Rotate tab: turntable rotation of the model around the automatic pivot. The camera does not move.
    /// Horizontal drag spins around world up; vertical drag tilts around the camera's right axis.
    /// </summary>
    public sealed class RotateDrag : IDragBehaviour
    {
        private readonly ModelRoot _model;
        private readonly PivotService _pivot;
        private readonly CameraRig _camera;
        private readonly PivotMarker _marker;
        private readonly NavigationSettings _settings;

        public RotateDrag(ModelRoot model, PivotService pivot, CameraRig camera, PivotMarker marker,
            NavigationSettings settings)
        {
            _model = model;
            _pivot = pivot;
            _camera = camera;
            _marker = marker;
            _settings = settings;
        }

        public void Begin(Vector2 screenPosition)
        {
            // Once per drag, not per frame: a pivot that moved during the drag would make the rotation wobble.
            _pivot.Recompute();
            _marker.Show(_pivot.Pivot, _camera.Camera);
        }

        public void Drag(Vector2 screenDelta)
        {
            var pivot = _pivot.Pivot;
            var k = _settings.rotateDegreesPerPixel;

            // Signs chosen so the near side of the model follows the mouse:
            // positive rotation about +Y moves a near point to the left, so dragging right needs a negative angle;
            // positive rotation about camera-right moves a near point up, so dragging up needs a positive angle.
            _model.RotateAround(pivot, Vector3.up, -screenDelta.x * k);
            _model.RotateAround(pivot, _camera.Right, screenDelta.y * k);
        }

        public void End() => _marker.Hide();
    }
}
