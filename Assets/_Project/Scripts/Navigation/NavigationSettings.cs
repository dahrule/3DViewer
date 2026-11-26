using System;
using UnityEngine;

namespace Viewer.Navigation
{
    /// <summary>Tuning values, edited on ViewerBootstrap in the Inspector.</summary>
    [Serializable]
    public sealed class NavigationSettings
    {
        [Tooltip("Degrees the model turns per pixel of mouse movement.")]
        public float rotateDegreesPerPixel = 0.3f;

        [Tooltip("Fraction of the distance to the zoom target covered per wheel notch.")]
        [Range(0.01f, 0.5f)]
        public float zoomStep = 0.15f;

        [Tooltip("Closest the camera may get to the zoom target, in world units.")]
        public float minZoomDistance = 0.05f;

        [Tooltip("Farthest zoom-out, as a multiple of the model's bounding radius.")]
        public float maxZoomDistanceFactor = 10f;

        [Tooltip("Extra room around the model in the starting view (1 = tight fit).")]
        public float framingPadding = 1.1f;
    }
}
