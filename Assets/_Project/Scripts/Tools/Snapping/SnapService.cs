using System.Collections.Generic;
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
        private readonly SnapSettings _settings;

        // Found once per part, the first time it is hit. A part without a mesh is stored as null.
        private readonly Dictionary<Collider, MeshFeatures> _featuresByPart = new Dictionary<Collider, MeshFeatures>();

        public SnapService(ModelRoot model, CameraRig camera, SnapSettings settings)
        {
            _model = model;
            _camera = camera;
            _settings = settings;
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

            MeshFeatures features = GetFeatures(hit.collider);
            if (features != null && _settings.drawDebug)
            {
                DrawFeatures(features, hit.collider.transform);
            }

            

            result = new SnapResult(hit.point, SnapKind.Surface, hit.collider);
            
            Debug.Log("[Snap] " + result.Kind + " on " + result.Part.name);
            
            return true;
        }

        private MeshFeatures GetFeatures(Collider part)
        {
            MeshFeatures features;
            if (_featuresByPart.TryGetValue(part, out features))
            {
                return features;
            }

            Mesh mesh = FindMesh(part);
            if (mesh != null)
            {
                features = new MeshFeatures(mesh, _settings.edgeAngleDegrees, _settings.weldTolerance);
                Debug.Log("[Snap] " + part.name + ": " + features.Edges.Count + " edges, " +
                          features.Corners.Count + " corners.");
            }

            _featuresByPart.Add(part, features);
            return features;
        }

        // ModelRoot adds a MeshCollider to each part; otherwise fall back to the part's MeshFilter.
        private static Mesh FindMesh(Collider part)
        {
            MeshCollider meshCollider = part as MeshCollider;
            if (meshCollider != null && meshCollider.sharedMesh != null)
            {
                return meshCollider.sharedMesh;
            }

            MeshFilter filter = part.GetComponent<MeshFilter>();
            if (filter != null)
            {
                return filter.sharedMesh;
            }

            return null;
        }

        // Debug only: edges in yellow, corners as small cyan crosses, for one frame.
        // Visible in the Scene view, and in the Game view when its Gizmos button is on.
        private void DrawFeatures(MeshFeatures features, Transform part)
        {
            foreach (FeatureEdge edge in features.Edges)
            {
                Debug.DrawLine(part.TransformPoint(edge.Start), part.TransformPoint(edge.End), Color.yellow);
            }

            foreach (Vector3 cornerLocal in features.Corners)
            {
                Vector3 corner = part.TransformPoint(cornerLocal);
                float size = 6f * _camera.WorldUnitsPerPixelAt(Mathf.Max(_camera.DepthOf(corner), 0.001f));
                Debug.DrawLine(corner - Vector3.right * size, corner + Vector3.right * size, Color.cyan);
                Debug.DrawLine(corner - Vector3.up * size, corner + Vector3.up * size, Color.cyan);
                Debug.DrawLine(corner - Vector3.forward * size, corner + Vector3.forward * size, Color.cyan);
            }
        }
    }

    
}
