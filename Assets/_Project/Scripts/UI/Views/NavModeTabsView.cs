using System;
using UnityEngine;
using Viewer.Navigation;
using UnityEngine.UI;


namespace Viewer.UI.Views
{
    /// <summary>
    /// The bottom bar: the Move / Rotate tabs and the quick-rotate buttons.
    /// It reports clicks and shows whichever mode the presenter tells it to.
    /// It never changes its own highlight on click, and it never rotates anything itself.
    /// </summary>
    public class NavModeTabsView : MonoBehaviour
    {
        /// <summary>One quick-rotate button and the rotation it stands for, set up in the Inspector.</summary>
        [Serializable]
        public struct QuickRotation
        {
            public ButtonView button;
            [Tooltip("World axis to turn around, e.g. (0, 1, 0) for Y.")]
            public Vector3 axis;
            public float degrees;
        }

        [SerializeField] private ButtonView moveButton;
        [SerializeField] private ButtonView rotateButton;

        [Tooltip("90° Y, 90° X, 180° Z: each button with its axis and angle.")]
        [SerializeField] private QuickRotation[] quickRotations = new QuickRotation[0];

        [SerializeField] private Button[] disabledButtons = Array.Empty<Button>();

        public event Action<NavMode> ModeClicked;
        public event Action<Vector3, float> QuickRotateClicked;

        private void Awake()
        {
            moveButton.Clicked += OnMoveClicked;
            rotateButton.Clicked += OnRotateClicked;

            foreach (QuickRotation rotation in quickRotations)
            {
                QuickRotation current = rotation;   // this button's own copy, used when it's clicked
                current.button.Clicked += delegate
                {
                    OnQuickRotateClicked(current);
                };
            }

            DisableButtons();
        }

        public void SetSelected(NavMode mode)
        {
            moveButton.SetSelected(mode == NavMode.Move);
            rotateButton.SetSelected(mode == NavMode.Rotate);
        }

        private void OnMoveClicked()
        {
            if (ModeClicked != null)
            {
                ModeClicked(NavMode.Move);
            }
        }

        private void OnRotateClicked()
        {
            if (ModeClicked != null)
            {
                ModeClicked(NavMode.Rotate);
            }
        }

        private void OnQuickRotateClicked(QuickRotation rotation)
        {
            if (QuickRotateClicked != null)
            {
                QuickRotateClicked(rotation.axis, rotation.degrees);
            }
        }

        private void DisableButtons()
        {
            foreach (var button in disabledButtons) button.interactable = false;
        }
    }
}