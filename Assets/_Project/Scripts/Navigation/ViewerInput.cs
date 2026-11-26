using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/// <summary>
/// Lives on [Viewer]. Reads the mouse every frame and sends it to the right place.
///   Left press  → (later: the open tool first) → NavigationController
///   Scroll      → CameraController.Zoom
/// Presses and scrolls over UI are ignored.
/// </summary>
public class ViewerInput : MonoBehaviour
{
    [SerializeField] private NavigationController navigation;
    [SerializeField] private CameraController cameraController;

    private bool navigationOwnsDrag;

    private void Awake()
    {
        if (navigation == null) Debug.LogError("[Input] Navigation is not assigned.");
        if (cameraController == null) Debug.LogError("[Input] Camera Controller is not assigned.");
    }

    private void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null)
        {
            return; // no mouse connected
        }

        Vector2 position = mouse.position.ReadValue();
        bool overUI = IsPointerOverUI();

        // Press: decide who owns this drag.
        if (mouse.leftButton.wasPressedThisFrame && !overUI)
        {
            // Step 3 will ask the open tool first, here.
            navigationOwnsDrag = navigation.BeginDrag(position);
        }

        // Held: keep sending to the owner, even if the cursor passes over UI.
        if (navigationOwnsDrag && mouse.leftButton.isPressed)
        {
            navigation.Drag(position);
        }

        // Release: tell the owner, then forget it.
        if (navigationOwnsDrag && mouse.leftButton.wasReleasedThisFrame)
        {
            navigation.EndDrag(position);
            navigationOwnsDrag = false;
        }

        // Scroll always zooms (unless over UI).
        float scroll = mouse.scroll.ReadValue().y;
        if (scroll != 0f && !overUI)
        {
            cameraController.Zoom(position, scroll);
        }
    }

    private static bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
}