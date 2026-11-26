using UnityEngine;

namespace Viewer.Core
{
    /// <summary>
    /// A tool from the left rail. Plain C#; it gets its dependencies through its constructor.
    /// Step 1 only defines the contract so InputRouter can offer input to "the open tool first".
    /// ToolController and ActiveSlot arrive in Step 2.
    /// </summary>
    public interface ITool
    {
        void Enter();

        /// <summary>Cancels unfinished work. Finished work stays.</summary>
        void Exit();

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
