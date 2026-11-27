using System;
using System.Collections.Generic;
using Viewer.Core;

namespace Viewer.Tools
{
    /// <summary>
    /// Knows which tool belongs to which rail entry and which one is open.
    /// The one-open-at-a-time rule itself lives in ActiveSlot.
    /// </summary>
    public sealed class ToolController
    {
        private readonly Dictionary<ToolDefinition, ITool> _tools = new Dictionary<ToolDefinition, ITool>();
        private readonly ActiveSlot<ITool> _slot = new ActiveSlot<ITool>();

        public ITool Current => _slot.Current;
        public ToolDefinition CurrentDefinition { get; private set; }

        /// <summary>Raised after the new tool has entered. Presenters update the rail and the panel from it.</summary>
        public event Action<ToolDefinition, ITool> ToolChanged;

        public ToolController()
        {
            _slot.Changed += tool => ToolChanged?.Invoke(CurrentDefinition, tool);
        }

        public bool IsRegistered(ToolDefinition definition) => _tools.ContainsKey(definition);

        public void Register(ToolDefinition definition, ITool tool) => _tools.Add(definition, tool);

        public void Open(ToolDefinition definition)
        {
            // Clicking the tool that is already open does nothing.
            if (definition == CurrentDefinition) return;

            if (!_tools.TryGetValue(definition, out var tool))
                throw new InvalidOperationException($"No tool registered for '{definition.id}'.");

            // Set before Activate, so ToolChanged listeners already see the new definition.
            CurrentDefinition = definition;
            _slot.Activate(tool);
        }
    }
}
