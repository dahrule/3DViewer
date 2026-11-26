using UnityEngine;

namespace Viewer.Navigation
{
    /// <summary>
    /// Strategy for a left-mouse drag that no tool consumed. PanDrag and RotateDrag implement it;
    /// NavigationController picks one per drag from the current NavMode.
    /// </summary>
    public interface IDragBehaviour
    {
        void Begin(Vector2 screenPosition);
        void Drag(Vector2 screenDelta);
        void End();
    }
}
