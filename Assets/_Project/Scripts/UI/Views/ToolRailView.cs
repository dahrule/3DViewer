using System;
using System.Collections.Generic;
using UnityEngine;
using Viewer.Core;

namespace Viewer.UI.Views
{
    /// <summary>
    /// The left tool rail. Creates one button per definition, reports clicks, and shows whichever
    /// tool the presenter says is selected. It never highlights a button on click by itself.
    /// </summary>
    public sealed class ToolRailView : MonoBehaviour
    {
        [SerializeField] private ToolButtonView buttonPrefab;
        [SerializeField] private Transform buttonContainer;

        private readonly Dictionary<ToolDefinition, ToolButtonView> _buttons =
            new Dictionary<ToolDefinition, ToolButtonView>();

        public event Action<ToolDefinition> ToolClicked;

        public void Build(IReadOnlyList<ToolDefinition> definitions)
        {
            foreach (var definition in definitions)
            {
                var button = Instantiate(buttonPrefab, buttonContainer);
                button.name = $"ToolButton_{definition.id}";
                button.Setup(definition.icon, definition.label);
                button.Clicked += () => ToolClicked?.Invoke(definition);
                _buttons.Add(definition, button);
            }
        }

        /// <summary>Null clears the highlight.</summary>
        public void SetSelected(ToolDefinition definition)
        {
            foreach (var pair in _buttons) pair.Value.SetSelected(pair.Key == definition);
        }
    }
}
