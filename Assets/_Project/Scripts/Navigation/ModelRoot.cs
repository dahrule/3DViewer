using System.Collections.Generic;
using UnityEngine;
using Viewer.Core;

namespace Viewer.Navigation
{
    /// <summary>
    /// Sits on the empty parent of the B1007 model. Rotation turns this transform, never the camera.
    /// Measurements (Step 3) become its children, so they turn with the model for free.
    /// </summary>
    public sealed class ModelRoot : MonoBehaviour
    {
        private readonly List<Collider> _colliders = new List<Collider>();
        private Vector3 _startPosition;
        private Quaternion _startRotation;
        private ViewerReset _reset;

        /// <summary>World-space bounds of the model in its starting pose.</summary>
        public Bounds StartBounds { get; private set; }

        public void Init(ViewerReset reset)
        {
            AddMeshColliders();

            _startPosition = transform.position;
            _startRotation = transform.rotation;
            StartBounds = CalculateWorldBounds();

            _reset = reset;
            _reset.ResetRequested += RestoreStart;
        }

        private void OnDestroy()
        {
            if (_reset != null) _reset.ResetRequested -= RestoreStart;
        }

        public void RotateAround(Vector3 pivot, Vector3 axis, float degrees)
        {
            transform.RotateAround(pivot, axis, degrees);
        }

        /// <summary>
        /// Closest hit on the model only. Each collider is tested directly, so no layer setup is needed
        /// and nothing else in the scene (UI, markers) can be hit by mistake.
        /// </summary>
        public bool Raycast(Ray ray, out RaycastHit closest)
        {
            // Colliders follow their transform only at the physics step. We rotate the model in Update,
            // so without this the ray would test last frame's pose.
            Physics.SyncTransforms();

            closest = default;
            var found = false;
            var bestDistance = float.PositiveInfinity;

            foreach (var c in _colliders)
            {
                // Passing bestDistance as the max lets each test skip anything farther than the current best.
                if (c.Raycast(ray, out var hit, bestDistance))
                {
                    closest = hit;
                    bestDistance = hit.distance;
                    found = true;
                }
            }

            return found;
        }

        public Bounds CalculateWorldBounds()
        {
            var renderers = GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return new Bounds(transform.position, Vector3.zero);

            var bounds = renderers[0].bounds;
            for (var i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
            return bounds;
        }

        private void AddMeshColliders()
        {
            foreach (var filter in GetComponentsInChildren<MeshFilter>())
            {
                if (!filter.TryGetComponent(out Collider existing))
                {
                    var meshCollider = filter.gameObject.AddComponent<MeshCollider>();
                    meshCollider.sharedMesh = filter.sharedMesh;
                    existing = meshCollider;
                }

                _colliders.Add(existing);
            }
        }

        private void RestoreStart()
        {
            transform.SetPositionAndRotation(_startPosition, _startRotation);
        }
    }
}
