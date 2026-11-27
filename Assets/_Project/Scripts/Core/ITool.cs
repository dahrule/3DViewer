using UnityEngine;

namespace Viewer.Core
{
    /// <summary>
    /// A tool from the left rail. Plain C#; it gets its dependencies through its constructor.
    /// Enter and Exit come from IActivatable, so ToolController can hold tools in an ActiveSlot.
    /// </summary>
    public interface ITool : IActivatable
    {
        /// <summary>
        /// Return true to own the whole press-drag-release gesture.
        /// Ownership is decided once, here, so a press can never both place a point and move the view.
        /// </summary>
        bool OnPointerDown(Vector2 screenPosition);

        /// <summary>Only called for gestures this tool owns.</summary>
        void OnPointerDrag(Vector2 screenPosition);

        /// <summary>Only called for gestures this tool owns.</summary>
        void OnPointerUp(Vector2 screenPosition);

        /// <summary>Hover with no button held (used later by the snap marker).</summary>
        void OnPointerMove(Vector2 screenPosition);
    }
}
