using System;
using UnityEngine;
using UnityEngine.UI;

namespace Viewer.UI.Views
{
    /// <summary>
    /// The header bar. No logic: it reports clicks and owns its buttons.
    /// Step 1 wires Reset only; the view-preset button joins in Step 5.
    /// </summary>
    public sealed class HeaderView : MonoBehaviour
    {
        [SerializeField] private Button resetButton;

        [Tooltip("Header controls the PDF doesn't name (back, help, fullscreen, presets until Step 5). Shown disabled.")]
        [SerializeField] private Button[] disabledButtons = Array.Empty<Button>();

        public event Action ResetClicked;

        private void Awake()
        {
            resetButton.onClick.AddListener(() => ResetClicked?.Invoke());
            DisableButtons();
        }

        private void DisableButtons()
        {
            foreach (var button in disabledButtons) button.interactable = false;
        }
    }
}
