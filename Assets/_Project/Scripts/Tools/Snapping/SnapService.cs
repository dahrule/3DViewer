using UnityEngine;
using Viewer.Navigation;

namespace Viewer.Tools.Snapping
{
    /// <summary>
    /// Answers "where would a point land under this pointer?".
    /// Priority, as the brief asks: a corner, then an edge, then the surface under the pointer.
    /// Shared: every tool or mode that places points gets this same instance.
    /// Step 4a: surface only. Corners (4c) and edges (4d) are added inside TrySnap, before the surface.
    /// </summary>
    public sealed class SnapService
    {
        private readonly ModelRoot _model;
        private readonly CameraRig _camera;

        public SnapService(ModelRoot model, CameraRig camera)
        {
            _model = model;
            _camera = camera;
        }

        /// <summary>False when the pointer is not over the model.</summary>
        public bool TrySnap(Vector2 screenPosition, out SnapResult result)
        {
            Ray ray = _camera.ScreenRay(screenPosition);

            RaycastHit hit;
            if (!_model.Raycast(ray, out hit))
            {
                result = default;
                return false;
            }

            // 4c adds: if a corner of the hit part is near the pointer, snap to it.
            // 4d adds: else, if an edge of the hit part is near the pointer, snap onto it.

            result = new SnapResult(hit.point, SnapKind.Surface, hit.collider);
            
            Debug.Log("[Snap] " + result.Kind + " on " + result.Part.name);
            
            return true;
        }
    }
}
