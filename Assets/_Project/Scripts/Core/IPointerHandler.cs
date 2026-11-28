using UnityEngine;

namespace Viewer.Core
{
    /// <summary>
    /// Pointer events handed out by InputRouter. Shared by tools and by measure modes,
    /// because MeasureTool forwards each event to its active mode.
    /// </summary>
    public interface IPointerHandler
    {
        /// <summary>
        /// Return true to own the whole press-drag-release gesture.
        /// Ownership is decided once, here, so a press can never both place a point and move the view.
        /// </summary>
        bool OnPointerDown(Vector2 screenPosition);

        /// <summary>Only called for gestures this handler owns.</summary>
        void OnPointerDrag(Vector2 screenPosition);

        /// <summary>Only called for gestures this handler owns.</summary>
        void OnPointerUp(Vector2 screenPosition);

        /// <summary>Hover with no button held (used later by the snap marker).</summary>
        void OnPointerMove(Vector2 screenPosition);
    }
}