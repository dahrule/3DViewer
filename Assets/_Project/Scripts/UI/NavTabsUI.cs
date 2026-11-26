using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Lives on the NavTabs panel (bottom of the screen).
/// Translates the Move / Rotate tabs into NavigationController.SetMode.
/// The highlight is handled by Unity's Toggle Group; this script holds no logic.
/// </summary>
public class NavTabsUI : MonoBehaviour
{
    [SerializeField] private Toggle moveToggle;
    [SerializeField] private Toggle rotateToggle;
    [SerializeField] private NavigationController navigation;

    private void Awake()
    {
        if (moveToggle == null) Debug.LogError("[UI] NavTabs: Move Toggle is not assigned.");
        if (rotateToggle == null) Debug.LogError("[UI] NavTabs: Rotate Toggle is not assigned.");
        if (navigation == null) Debug.LogError("[UI] NavTabs: Navigation is not assigned.");

        moveToggle.onValueChanged.AddListener(OnMoveChanged);
        rotateToggle.onValueChanged.AddListener(OnRotateChanged);
    }

    private void Start()
    {
        // Make the controller match whichever tab is on at start.
        navigation.SetMode(rotateToggle.isOn ? NavigationController.Mode.Rotate : NavigationController.Mode.Move);
    }

    private void OnDestroy()
    {
        if (moveToggle != null) moveToggle.onValueChanged.RemoveListener(OnMoveChanged);
        if (rotateToggle != null) rotateToggle.onValueChanged.RemoveListener(OnRotateChanged);
    }

    // A Toggle Group fires twice per click: the old tab turns off, the new one turns on.
    // Only react to the tab that turned ON.
    private void OnMoveChanged(bool isOn)
    {
        if (isOn)
        {
            Debug.Log("[UI] Move tab selected");
            navigation.SetMode(NavigationController.Mode.Move);
        }
    }

    private void OnRotateChanged(bool isOn)
    {
        if (isOn)
        {
            Debug.Log("[UI] Rotate tab selected");
            navigation.SetMode(NavigationController.Mode.Rotate);
        }
    }
}