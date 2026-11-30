using System;
using UnityEngine;

namespace Viewer.Tools.Snapping
{
    /// <summary>Snapping tuning values, edited on ViewerBootstrap in the Inspector.</summary>
    [Serializable]
    public sealed class SnapSettings
    {
        [Tooltip("How close, in screen pixels, the pointer must be to a corner or edge to snap to it.")]
        public float radiusPixels = 12f;

        [Tooltip("An edge counts as real when its two faces bend by more than this angle. A diagonal across a flat face is 0°.")]
        [Range(1f, 89f)]
        public float edgeAngleDegrees = 30f;

        [Tooltip("Vertices closer than this, in mesh units, are treated as one point.")]
        public float weldTolerance = 0.0001f;

        [Tooltip("While dragging, draw the detected edges (yellow) and corners (cyan) of the part under the pointer.")]
        public bool drawDebug = true;
    }
}
