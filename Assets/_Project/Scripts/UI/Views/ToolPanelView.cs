using System;
using System.Collections.Generic;
using UnityEngine;
using Viewer.Core;

namespace Viewer.UI.Views
{
    /// <summary>
    /// The right-hand panel of mode buttons for the open tool. Rebuilt each time a tool with modes opens.
    /// Uses the same button prefab as the rail: icon, label, highlight, click.
    /// </summary>
    public sealed class ToolPanelView : MonoBehaviour
    {
        [SerializeField] private ToolButtonView buttonPrefab;
        [SerializeField] private Transform buttonContainer;

        private readonly Dictionary<ModeDefinition, ToolButtonView> _buttons =
            new Dictionary<ModeDefinition, ToolButtonView>();

        public event Action<ModeDefinition> ModeClicked;

        public void Build(IReadOnlyList<ModeDefinition> definitions)
        {
            // Remove the previous tool's buttons. Destroy happens at the end of the frame,
            // so detach them first, or the layout would count them for one frame.
            foreach (var button in _buttons.Values)
            {
                button.transform.SetParent(null);
                Destroy(button.gameObject);
            }
            _buttons.Clear();

            foreach (var definition in definitions)
            {
                var button = Instantiate(buttonPrefab, buttonContainer);
                button.name = $"ModeButton_{definition.id}";
                button.Setup(definition.icon, definition.label);
                button.Clicked += () => ModeClicked?.Invoke(definition);
                _buttons.Add(definition, button);
            }
        }

        /// <summary>Null clears the highlight.</summary>
        public void SetSelected(ModeDefinition definition)
        {
            foreach (var pair in _buttons) pair.Value.SetSelected(pair.Key == definition);
        }

        public void Show() => gameObject.SetActive(true);
        public void Hide() => gameObject.SetActive(false);
    }
}