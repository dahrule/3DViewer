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

            // 1. A corner of the hit part near the pointer wins.
            Vector3 corner;
            if (features != null && TrySnapToCorner(features, hit.collider.transform, screenPosition, out corner))
            {
                result = new SnapResult(corner, SnapKind.Corner, hit.collider);
                return true;
            }

            // 2. Else, a point on an edge of the hit part near the pointer.
            Vector3 edgePoint;
            if (features != null && TrySnapToEdge(features, hit.collider.transform, screenPosition, ray, out edgePoint))
            {
                result = new SnapResult(edgePoint, SnapKind.Edge, hit.collider);
                return true;
            }

            // 3. Otherwise, the surface under the pointer.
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

        /// <summary>
        /// The visible corner closest to the pointer on screen, if one is within the snap radius.
        /// Distances are measured in screen pixels, so snapping feels the same at any zoom.
        /// </summary>
        private bool TrySnapToCorner(MeshFeatures features, Transform part, Vector2 screenPosition, out Vector3 bestCorner)
        {
            bestCorner = Vector3.zero;
            bool found = false;
            float bestDistance = _settings.radiusPixels;

            foreach (Vector3 cornerLocal in features.Corners)
            {
                Vector3 corner = part.TransformPoint(cornerLocal);
                Vector3 onScreen = _camera.Camera.WorldToScreenPoint(corner);

                // z is the distance in front of the camera; a corner behind the camera can't be snapped to.
                if (onScreen.z <= 0f)
                {
                    continue;
                }

                float distance = Vector2.Distance(screenPosition, new Vector2(onScreen.x, onScreen.y));
                if (distance > bestDistance)
                {
                    continue;
                }

                // Close enough on screen, but is it hidden behind the model? Only checked for these few candidates.
                if (!IsVisible(corner))
                {
                    continue;
                }

                bestCorner = corner;
                bestDistance = distance;
                found = true;
            }

            if (found && _settings.drawDebug)
            {
                DrawCross(bestCorner, 20f, Color.green);
            }

            return found;
        }

        /// <summary>
        /// The visible point on an edge closest to the pointer, if one is within the snap radius on screen.
        /// For each edge, the point used is the one closest to the pointer's ray in 3D, so it sits exactly
        /// under the pointer even along long edges seen in perspective.
        /// </summary>
        private bool TrySnapToEdge(MeshFeatures features, Transform part, Vector2 screenPosition, Ray ray,
            out Vector3 bestPoint)
        {
            bestPoint = Vector3.zero;
            bool found = false;
            float bestDistance = _settings.radiusPixels;

            foreach (FeatureEdge edge in features.Edges)
            {
                Vector3 start = part.TransformPoint(edge.Start);
                Vector3 end = part.TransformPoint(edge.End);
                Vector3 point = ClosestPointOnSegmentToRay(start, end, ray);

                Vector3 onScreen = _camera.Camera.WorldToScreenPoint(point);
                if (onScreen.z <= 0f)
                {
                    continue;
                }

                float distance = Vector2.Distance(screenPosition, new Vector2(onScreen.x, onScreen.y));
                if (distance > bestDistance)
                {
                    continue;
                }

                if (!IsVisible(point))
                {
                    continue;
                }

                bestPoint = point;
                bestDistance = distance;
                found = true;
            }

            if (found && _settings.drawDebug)
            {
                DrawCross(bestPoint, 20f, Color.magenta);
            }

            return found;
        }


        /// <summary>
        /// True if nothing of the model is between the camera and this point.
        /// The point lies on the model's surface, so the ray is allowed to hit it right at (or just before) the point.
        /// </summary>
        private bool IsVisible(Vector3 point)
        {
            Vector3 fromCamera = point - _camera.Position;
            float distance = fromCamera.magnitude;
            if (distance < 1e-5f)
            {
                return true;
            }

            RaycastHit hit;
            if (!_model.Raycast(new Ray(_camera.Position, fromCamera / distance), out hit))
            {
                return true;
            }

            // A small allowance for the surface the point sits on (rounding, and faces meeting at the point).
            float allowance = 0.001f + distance * 0.002f;
            return hit.distance >= distance - allowance;
        }

        /// <summary>
        /// The point on the segment start-end that comes closest to the ray.
        /// Standard closest-points-between-two-lines maths, with the answer kept within the segment.
        /// </summary>
        private static Vector3 ClosestPointOnSegmentToRay(Vector3 start, Vector3 end, Ray ray)
        {
            Vector3 segment = end - start;
            Vector3 fromStart = ray.origin - start;

            float rayDotSegment = Vector3.Dot(ray.direction, segment);
            float segmentLengthSquared = Vector3.Dot(segment, segment);
            float rayDotFromStart = Vector3.Dot(ray.direction, fromStart);
            float segmentDotFromStart = Vector3.Dot(segment, fromStart);

            if (segmentLengthSquared < 1e-12f)
            {
                return start;   // a zero-length edge
            }

            // The ray's direction has length 1, so the "ray dot ray" term is 1.
            float denominator = segmentLengthSquared - rayDotSegment * rayDotSegment;

            float alongSegment;
            if (denominator < 1e-9f)
            {
                // Ray and edge are parallel: every point is equally close; use the one level with the ray's start.
                alongSegment = segmentDotFromStart / segmentLengthSquared;
            }
            else
            {
                alongSegment = (segmentDotFromStart - rayDotSegment * rayDotFromStart) / denominator;
            }

            // 0 = the edge's start, 1 = its end. Outside that range means beyond the edge: clamp to the nearest end.
            alongSegment = Mathf.Clamp01(alongSegment);
            return start + segment * alongSegment;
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

        // Debug only: a small 3D cross of a fixed size on screen.
        private void DrawCross(Vector3 point, float pixels, Color colour)
        {
            float size = pixels * _camera.WorldUnitsPerPixelAt(Mathf.Max(_camera.DepthOf(point), 0.001f));
            Debug.DrawLine(point - Vector3.right * size, point + Vector3.right * size, colour);
            Debug.DrawLine(point - Vector3.up * size, point + Vector3.up * size, colour);
            Debug.DrawLine(point - Vector3.forward * size, point + Vector3.forward * size, colour);
        }


    }
}
