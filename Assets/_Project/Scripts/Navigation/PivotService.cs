using UnityEngine;
using Viewer.Core;

namespace Viewer.Navigation
{
    /// <summary>
    /// Owns the automatic pivot. The pivot is only a stored point, not a parent transform, so changing it
    /// can never move the model on screen. RotateDrag asks for a recompute once at the start of each drag.
    /// </summary>
    public sealed class PivotService
    {
        private readonly CameraRig _camera;
        private readonly ModelRoot _model;
        private readonly Vector3 _startPivot;

        public Vector3 Pivot { get; private set; }

        public PivotService(CameraRig camera, ModelRoot model, ViewerReset reset)
        {
            _camera = camera;
            _model = model;

            // Saved once, so Reset does not depend on whether ModelRoot has already restored itself.
            _startPivot = model.StartBounds.center;
            Pivot = _startPivot;

            reset.ResetRequested += () => Pivot = _startPivot;
        }

        public void Recompute()
        {
            var centre = _camera.CentreRay();

            // 1. The model is under the middle of the view: rotate around exactly what the user looks at.
            if (_model.Raycast(centre, out var hit))
            {
                Pivot = hit.point;
                return;
            }

            // 2. Miss: stay on the centre ray, at the previous pivot's depth, so the rotation still feels
            //    centred on the view and the distance does not jump.
            var depth = _camera.DepthOf(Pivot);

            // 3. If the old pivot is now behind the camera (zoomed or panned past it), use the model's centre depth.
            if (depth <= 0f) depth = _camera.DepthOf(_model.CalculateWorldBounds().center);

            // 4. Still nothing sensible in front of the camera: keep the old pivot.
            if (depth <= 0f) return;

            Pivot = centre.GetPoint(depth);
        }
    }
}
