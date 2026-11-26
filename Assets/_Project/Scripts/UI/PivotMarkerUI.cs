using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Lives on the PivotMarker image (Canvas). Shows a small dot at the pivot while the user rotates.
/// It only listens and displays: NavigationController says when rotating starts/ends,
/// AutoPivot says where the pivot is.
///
/// The GameObject stays active; only the Image is switched on/off, so this script keeps
/// receiving events and LateUpdate.
/// </summary>
[RequireComponent(typeof(Image))]
public class PivotMarkerUI : MonoBehaviour
{
    [SerializeField] private NavigationController navigation;
    [SerializeField] private AutoPivot autoPivot;
    [SerializeField] private Camera viewCamera;

    private Image image;

    private void Awake()
    {
        if (navigation == null) Debug.LogError("[UI] PivotMarker: Navigation is not assigned.");
        if (autoPivot == null) Debug.LogError("[UI] PivotMarker: Auto Pivot is not assigned.");
        if (viewCamera == null) Debug.LogError("[UI] PivotMarker: View Camera is not assigned.");

        image = GetComponent<Image>();
        image.raycastTarget = false; // never block mouse clicks
        image.enabled = false;       // hidden until a rotation starts

        navigation.RotateStarted += OnRotateStarted;
        navigation.RotateEnded += OnRotateEnded;
    }

    private void OnDestroy()
    {
        if (navigation != null)
        {
            navigation.RotateStarted -= OnRotateStarted;
            navigation.RotateEnded -= OnRotateEnded;
        }
    }

    private void OnRotateStarted()
    {
        image.enabled = true;
        MoveToPivot();
    }

    private void OnRotateEnded()
    {
        image.enabled = false;
    }

    // After the model has rotated this frame, put the dot exactly on the pivot.
    private void LateUpdate()
    {
        if (image.enabled)
        {
            MoveToPivot();
        }
    }

    // Screen Space - Overlay canvas: a UI element's position is in screen pixels.
    private void MoveToPivot()
    {
        transform.position = viewCamera.WorldToScreenPoint(autoPivot.PivotWorld);
    }
}