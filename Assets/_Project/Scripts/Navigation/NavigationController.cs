using System;
using UnityEngine;

/// <summary>
/// Lives on [Viewer]. Decides what a left-mouse drag does:
///   Move   → pan the camera
///   Rotate → turn the model around the pivot (the camera stays still)
/// </summary>
public class NavigationController : MonoBehaviour
{
    public enum Mode
    {
        Move,
        Rotate
    }

    [SerializeField] private CameraController cameraController;
    [SerializeField] private ModelController modelController;
    [SerializeField] private AutoPivot autoPivot;
    [SerializeField] private Mode mode = Mode.Move;

    [Tooltip("Degrees the model turns per pixel of mouse movement.")]
    [SerializeField, Range(0.05f, 1f)] private float rotateSpeed = 0.3f;

    private Mode dragMode;               // the mode used for the drag in progress
    private Vector2 lastPointerPosition; // for rotate: how far the mouse moved since last frame
    private Vector3 pivot;               // for rotate: the point the model turns around (fixed during a drag)

    /// <summary>Announced when a rotate drag starts / ends (the pivot marker listens).</summary>
    public event Action RotateStarted;
    public event Action RotateEnded;

    public Mode CurrentMode => mode;

    private void Awake()
    {
        if (cameraController == null) Debug.LogError("[Nav] Camera Controller is not assigned.");
        if (modelController == null) Debug.LogError("[Nav] Model Controller is not assigned.");
        if (autoPivot == null) Debug.LogError("[Nav] Auto Pivot is not assigned.");
    }

    public void SetMode(Mode newMode)
    {
        mode = newMode;
        Debug.Log($"[Nav] Mode = {mode}");
    }

    /// <summary>Called on mouse press. Returns true if navigation takes this drag.</summary>
    public bool BeginDrag(Vector2 screenPosition)
    {
        dragMode = mode; // keep the same behaviour until release
        lastPointerPosition = screenPosition;

        switch (dragMode)
        {
            case Mode.Move:
                cameraController.BeginPan(screenPosition);
                Debug.Log("[Nav] Pan started");
                break;

            case Mode.Rotate:
                // Pick the pivot once, at the start of the drag. It stays fixed until release,
                // so the rotation never wobbles.
                pivot = autoPivot.ChoosePivot();
                Debug.Log($"[Nav] Rotate started around {pivot}");
                RotateStarted?.Invoke();
                break;
        }

        return true;
    }

    public void Drag(Vector2 screenPosition)
    {
        switch (dragMode)
        {
            case Mode.Move:
                cameraController.Pan(screenPosition);
                break;

            case Mode.Rotate:
                RotateModel(screenPosition);
                break;
        }
    }

    public void EndDrag(Vector2 screenPosition)
    {
        if (dragMode == Mode.Rotate)
        {
            RotateEnded?.Invoke();
        }

        Debug.Log($"[Nav] {dragMode} ended");
    }

    private void RotateModel(Vector2 screenPosition)
    {
        Vector2 delta = screenPosition - lastPointerPosition;
        lastPointerPosition = screenPosition;

        if (delta == Vector2.zero)
        {
            return;
        }

        // The camera never rotates, so its up and right axes are the screen's axes.
        Vector3 screenUp = cameraController.transform.up;
        Vector3 screenRight = cameraController.transform.right;

        // Drag right → the near side of the model moves right (turn around the screen's vertical axis).
        modelController.RotateAround(pivot, screenUp, -delta.x * rotateSpeed);

        // Drag up → the near side of the model moves up (turn around the screen's horizontal axis).
        modelController.RotateAround(pivot, screenRight, delta.y * rotateSpeed);
    }
}