using UnityEngine;

namespace Viewer.Navigation
{
    /// <summary>
    /// The small ring shown at the pivot while the user rotates. It is a uGUI element placed at the
    /// pivot's screen position, so it is always the same size on screen and is never hidden inside the
    /// model (the pivot usually lies on the model's surface).
    /// Put it on a UI Image under the Canvas, with Raycast Target off so it never blocks clicks.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class PivotMarker : MonoBehaviour
    {
        private RectTransform _rect;
        private Canvas _canvas;

        public void Show(Vector3 worldPoint, Camera worldCamera)
        {
            if (_rect == null)
            {
                _rect = (RectTransform)transform;
                _canvas = GetComponentInParent<Canvas>(true);
            }

            Vector2 screenPoint = worldCamera.WorldToScreenPoint(worldPoint);
            var parent = (RectTransform)_rect.parent;
            var uiCamera = _canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : _canvas.worldCamera;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, screenPoint, uiCamera, out var local);
            _rect.localPosition = local;
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
