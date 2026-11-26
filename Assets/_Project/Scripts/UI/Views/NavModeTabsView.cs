using System;
using UnityEngine;
using UnityEngine.UI;
using Viewer.Navigation;

namespace Viewer.UI.Views
{
    /// <summary>
    /// The Move / Rotate tabs at the bottom. Reports which tab was clicked; shows whichever mode
    /// the presenter tells it to. It never changes its own highlight on click.
    /// </summary>
    public sealed class NavModeTabsView : MonoBehaviour
    {
        [SerializeField] private Button moveButton;
        [SerializeField] private Button rotateButton;

        [Tooltip("The light-blue background shown behind the selected tab.")]
        [SerializeField] private GameObject moveSelected;
        [SerializeField] private GameObject rotateSelected;

        [Tooltip("90° Y, 90° X, 180° Z: not named in the PDF, so shown disabled.")]
        [SerializeField] private Button[] disabledButtons = Array.Empty<Button>();

        public event Action<NavMode> ModeClicked;

        private void Awake()
        {
            moveButton.onClick.AddListener(() => ModeClicked?.Invoke(NavMode.Move));
            rotateButton.onClick.AddListener(() => ModeClicked?.Invoke(NavMode.Rotate));
            foreach (var button in disabledButtons) button.interactable = false;
        }

        public void SetSelected(NavMode mode)
        {
            moveSelected.SetActive(mode == NavMode.Move);
            rotateSelected.SetActive(mode == NavMode.Rotate);
        }
    }
}
