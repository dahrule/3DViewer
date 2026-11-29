using System.Collections.Generic;
using UnityEngine;
using Viewer.Core;

namespace Viewer.Navigation
{
/// <summary>
/// The model's handle, on the empty parent of B1007. 
/// 1. It makes every part hittable (adds mesh colliders),
/// 2. rotates the model around a pivot,
/// 3. answers where a ray hits the model, and
/// 4. restores the starting pose on Reset.
/// Rotation turns the model, never the camera; measurements are its children, so they turn with it.
/// </summary>
    public class ModelRoot : MonoBehaviour
    {
        /// <summary>
    /// The model's colliders, collected once in Init. Raycast() tests only these, so it is fast
    /// (no search on every call) and nothing else in the scene can be hit by mistake.
    /// </summary>
        private readonly List<Collider> _colliders = new();
        private Vector3 _startPosition;
        private Quaternion _startRotation;
        private ViewerReset _reset;

        /// <summary>World-space bounds of the model in its starting pose.
        /// Framing the model, the first pivot and the zoom limit all use this stable value which doesn't change as the model rotates.
        /// </summary>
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
