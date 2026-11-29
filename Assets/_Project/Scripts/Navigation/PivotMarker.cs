using UnityEngine;
using UnityEngine.UI;

namespace Viewer.Navigation
{
    /// <summary>
    /// The pivot ring, on a small UI Image under the Canvas.
    /// 1. It shows the ring at the pivot's position on screen while the user rotates, and
    /// 2. hides it again.
    /// It is a UI element rather than a 3D object, so it is always the same size on screen and is never
    /// hidden inside the model (the pivot usually lies on the model's surface).
    /// Raycast Target must be off on its Image, so the ring never blocks clicks.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    [RequireComponent(typeof(Image))]
    public class PivotMarker : MonoBehaviour
    {
        private RectTransform _rect;
        private Canvas _canvas;

        private void Awake()
        {
            DisableRaycastTarget();

        }
        private void Validate()
        {
            DisableRaycastTarget();
        }   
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

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        private void DisableRaycastTarget()
        {
            Image imageComponent = GetComponent<Image>();
            if (imageComponent != null)
            {
                imageComponent.raycastTarget = false;
            }
        }
    }
}
