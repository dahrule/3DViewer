using UnityEngine;
using Viewer.Core;

namespace Viewer.Navigation
{
    /// <summary>
/// The camera's handle, on the Main Camera.
/// 1. It frames the model at start (moves back far enough to see all of it, along the direction set in the scene),
/// 2. pans the camera in its own plane and zooms it toward a target point,
/// 3. turns screen positions into rays (through a pixel, or through the centre of the view), and
/// 4. restores its starting position on Reset.
/// It also answers two measurements for others: a point's depth in front of the camera,
/// and how many world units one pixel covers at a given depth.
/// The camera never orbits: rotation turns the model, not the camera.
/// </summary>
    [RequireComponent(typeof(Camera))]
    public class CameraRig : MonoBehaviour
    {
        private Vector3 _startPosition;
        private Quaternion _startRotation;
        private ViewerReset _reset;

        public Camera Camera { get; private set; }
        public Vector3 Position => transform.position;
        public Vector3 Forward => transform.forward;
        public Vector3 Right => transform.right;
        public Vector3 Up => transform.up;

        public void Init(ViewerReset reset, Bounds frameBounds, float padding)
        {
            Camera = GetComponent<Camera>();
            if (Camera.orthographic)
                Debug.LogWarning("CameraRig expects a perspective camera; pan and framing maths assume one.", this);

            FrameBounds(frameBounds, padding);

            _startPosition = transform.position;
            _startRotation = transform.rotation;

            _reset = reset;
            _reset.ResetRequested += RestoreStart;
        }

        private void OnDestroy()
        {
            if (_reset != null) _reset.ResetRequested -= RestoreStart;
        }

        public Ray ScreenRay(Vector2 screenPosition) => Camera.ScreenPointToRay(screenPosition);

        /// <summary>Ray through the middle of the view. For a perspective camera its direction is Forward.</summary>
        public Ray CentreRay() => Camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        /// <summary>Distance of a world point in front of the camera, measured along Forward.</summary>
        public float DepthOf(Vector3 worldPoint) => Vector3.Dot(worldPoint - transform.position, transform.forward);

        /// <summary>How many world units one screen pixel covers at a given depth.</summary>
        public float WorldUnitsPerPixelAt(float depth)
        {
            var halfFov = Camera.fieldOfView * 0.5f * Mathf.Deg2Rad;
            var visibleHeight = 2f * depth * Mathf.Tan(halfFov);
            return visibleHeight / Camera.pixelHeight;
        }

        public void Translate(Vector3 worldDelta) => transform.position += worldDelta;

        /// <summary>
        /// Moves the camera along the line to <paramref name="target"/>, scaling the distance by
        /// <paramref name="distanceScale"/> (below 1 = closer). Moving along that line keeps the target
        /// at the same pixel, which is what makes zoom-toward-cursor feel anchored.
        /// </summary>
        public void DollyTowards(Vector3 target, float distanceScale, float minDistance, float maxDistance)
        {
            var toTarget = target - transform.position;
            var distance = toTarget.magnitude;
            if (distance < 1e-5f) return;

            var newDistance = distance * distanceScale;

            // Clamp only in the direction of travel, so a camera already past a limit is never pushed back.
            newDistance = Mathf.Max(newDistance, Mathf.Min(distance, minDistance));
            newDistance = Mathf.Min(newDistance, Mathf.Max(distance, maxDistance));

            transform.position = target - toTarget / distance * newDistance;
        }

        private void FrameBounds(Bounds bounds, float padding)
        {
            // Fit the bounds' enclosing sphere into the narrower of the two fields of view.
            var radius = bounds.extents.magnitude * padding;
            var halfVertical = Camera.fieldOfView * 0.5f * Mathf.Deg2Rad;
            var halfHorizontal = Mathf.Atan(Mathf.Tan(halfVertical) * Camera.aspect);
            var distance = radius / Mathf.Sin(Mathf.Min(halfVertical, halfHorizontal));

            transform.position = bounds.center - transform.forward * distance;
        }

        private void RestoreStart()
        {
            transform.SetPositionAndRotation(_startPosition, _startRotation);
        }
    }
}
