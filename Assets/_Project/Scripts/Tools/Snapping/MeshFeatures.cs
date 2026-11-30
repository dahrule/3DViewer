using System.Collections.Generic;
using UnityEngine;

namespace Viewer.Tools.Snapping
{
    /// <summary>One real edge of a part, in the part's own (mesh) coordinates.</summary>
    public readonly struct FeatureEdge
    {
        public Vector3 Start { get; }
        public Vector3 End { get; }

        public FeatureEdge(Vector3 start, Vector3 end)
        {
            Start = start;
            End = end;
        }
    }

    /// <summary>
    /// The real edges and corners of one mesh, found once and kept, in the mesh's own coordinates.
    /// A mesh is only triangles, so:
    /// 1. vertices at the same position are welded into one point (Unity duplicates them at sharp edges),
    /// 2. every triangle edge collects the directions (normals) of the faces that use it,
    /// 3. an edge is real when its faces bend by more than an angle, or when it has only one face (an open border);
    ///    this drops the diagonals that split flat faces into triangles,
    /// 4. a corner is where real edges meet, except where just two of them continue in a straight line.
    /// </summary>
    public sealed class MeshFeatures
    {
        // Two edges meeting at less than this bend still count as "continuing straight": not a corner.
        private const float StraightThroughDegrees = 170f;

        private readonly List<FeatureEdge> _edges = new List<FeatureEdge>();
        private readonly List<Vector3> _corners = new List<Vector3>();

        public IReadOnlyList<FeatureEdge> Edges
        {
            get { return _edges; }
        }

        public IReadOnlyList<Vector3> Corners
        {
            get { return _corners; }
        }

        public MeshFeatures(Mesh mesh, float edgeAngleDegrees, float weldTolerance)
        {
            Vector3[] vertices = mesh.vertices;
            int[] triangles = mesh.triangles;

            // 1. Weld: one index per distinct position.
            List<Vector3> positions = new List<Vector3>();
            int[] welded = WeldVertices(vertices, weldTolerance, positions);

            // 2. For every edge (pair of welded points), the normals of the faces that use it.
            Dictionary<long, List<Vector3>> facesPerEdge = new Dictionary<long, List<Vector3>>();
            for (int t = 0; t < triangles.Length; t += 3)
            {
                int a = welded[triangles[t]];
                int b = welded[triangles[t + 1]];
                int c = welded[triangles[t + 2]];

                // Skip triangles that collapsed after welding, or have no area.
                if (a == b || b == c || a == c)
                {
                    continue;
                }

                Vector3 normal = Vector3.Cross(positions[b] - positions[a], positions[c] - positions[a]);
                if (normal.sqrMagnitude < 1e-12f)
                {
                    continue;
                }
                normal.Normalize();

                AddFace(facesPerEdge, a, b, normal);
                AddFace(facesPerEdge, b, c, normal);
                AddFace(facesPerEdge, c, a, normal);
            }

            // 3. Keep the real edges, and remember at each point which way its real edges leave.
            Dictionary<int, List<Vector3>> edgeDirectionsAtPoint = new Dictionary<int, List<Vector3>>();
            foreach (KeyValuePair<long, List<Vector3>> pair in facesPerEdge)
            {
                if (!IsRealEdge(pair.Value, edgeAngleDegrees))
                {
                    continue;
                }

                int a = (int)(pair.Key >> 32);
                int b = (int)(pair.Key & 0xFFFFFFFFL);
                _edges.Add(new FeatureEdge(positions[a], positions[b]));

                AddDirection(edgeDirectionsAtPoint, a, positions[b] - positions[a]);
                AddDirection(edgeDirectionsAtPoint, b, positions[a] - positions[b]);
            }

            // 4. Corners: points where real edges meet, unless two of them just continue straight on.
            foreach (KeyValuePair<int, List<Vector3>> pair in edgeDirectionsAtPoint)
            {
                if (IsCorner(pair.Value))
                {
                    _corners.Add(positions[pair.Key]);
                }
            }
        }

        // Rounds every position to a grid of the tolerance; vertices in the same grid cell become one point.
        private static int[] WeldVertices(Vector3[] vertices, float tolerance, List<Vector3> positions)
        {
            int[] welded = new int[vertices.Length];
            Dictionary<Vector3Int, int> indexByCell = new Dictionary<Vector3Int, int>();

            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3 v = vertices[i];
                Vector3Int cell = new Vector3Int(
                    Mathf.RoundToInt(v.x / tolerance),
                    Mathf.RoundToInt(v.y / tolerance),
                    Mathf.RoundToInt(v.z / tolerance));

                int index;
                if (!indexByCell.TryGetValue(cell, out index))
                {
                    index = positions.Count;
                    positions.Add(v);
                    indexByCell.Add(cell, index);
                }

                welded[i] = index;
            }

            return welded;
        }

        // The same edge must get the same key whichever way round it is walked: smaller index first.
        private static long EdgeKey(int a, int b)
        {
            int low = Mathf.Min(a, b);
            int high = Mathf.Max(a, b);
            return ((long)low << 32) | (uint)high;
        }

        private static void AddFace(Dictionary<long, List<Vector3>> facesPerEdge, int a, int b, Vector3 normal)
        {
            long key = EdgeKey(a, b);
            List<Vector3> normals;
            if (!facesPerEdge.TryGetValue(key, out normals))
            {
                normals = new List<Vector3>();
                facesPerEdge.Add(key, normals);
            }
            normals.Add(normal);
        }

        private static void AddDirection(Dictionary<int, List<Vector3>> directions, int point, Vector3 direction)
        {
            List<Vector3> list;
            if (!directions.TryGetValue(point, out list))
            {
                list = new List<Vector3>();
                directions.Add(point, list);
            }
            list.Add(direction);
        }

        // One face: an open border. Exactly two: real if they bend enough. More than two: unusual geometry, keep it.
        private static bool IsRealEdge(List<Vector3> faceNormals, float edgeAngleDegrees)
        {
            if (faceNormals.Count != 2)
            {
                return true;
            }

            return Vector3.Angle(faceNormals[0], faceNormals[1]) > edgeAngleDegrees;
        }

        // Two edges going opposite ways in a straight line are one longer edge, so their meeting point isn't a corner.
        private static bool IsCorner(List<Vector3> edgeDirections)
        {
            if (edgeDirections.Count != 2)
            {
                return true;
            }

            return Vector3.Angle(edgeDirections[0], edgeDirections[1]) < StraightThroughDegrees;
        }
    }
}
