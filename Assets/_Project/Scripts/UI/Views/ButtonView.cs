using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Viewer.UI.Views
{
    /// <summary>One rail button. Lives on the ToolButton prefab; ToolRailView creates one per tool.</summary>
    public sealed class ButtonView : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Image icon;
        [SerializeField]  private TMP_Text label;
        [SerializeField] private GameObject selected;

        public event Action Clicked;

        private void Awake()
        {
            button.onClick.AddListener(() => Clicked?.Invoke());
        }

        public void Setup(Sprite iconSprite, string labelText)
        {
            icon.sprite = iconSprite;
            
            if (label != null)
            {
                label.text = labelText;
            }
            
        }

        public void SetSelected(bool isSelected)
        {
            if (selected != null)
            {
                selected.SetActive(isSelected);
            }
        }
    }
}
