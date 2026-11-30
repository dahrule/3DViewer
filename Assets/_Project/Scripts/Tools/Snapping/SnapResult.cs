using UnityEngine;

namespace Viewer.Tools.Snapping
{
    /// <summary>What a snapped point landed on.</summary>
    public enum SnapKind
    {
        Surface,
        Edge,
        Corner
    }

    /// <summary>Where a measure point would land: the point, what it snapped to, and which part it is on.</summary>
    public readonly struct SnapResult
    {
        /// <summary>World-space position of the point.</summary>
        public Vector3 Point { get; }

        public SnapKind Kind { get; }

        /// <summary>The part of the model the point is on.</summary>
        public Collider Part { get; }

        public SnapResult(Vector3 point, SnapKind kind, Collider part)
        {
            Point = point;
            Kind = kind;
            Part = part;
        }
    }
}
