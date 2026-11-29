using System;
using System.Collections.Generic;
using Viewer.Core;

namespace Viewer.Tools
{
    /// <summary>
    /// Knows which tool belongs to which rail entry, and keeps exactly one tool open.
    /// Opening a tool closes the open one first, so the old tool can cancel its unfinished work.
    /// </summary>
    public class ToolController
    {
        private readonly Dictionary<ToolDefinition, ITool> _tools = new();
        private ITool _current;

        /// <summary> Returns the open tool, or null if none is open.</summary>
        public ITool Current
        {
            get { return _current; }
        }

        public ToolDefinition CurrentDefinition { get; private set; }

        /// <summary>Raised after the new tool has opened. Presenters update the rail and the panel from it.</summary>
        public event Action<ToolDefinition, ITool> ToolChanged;

        public void Register(ToolDefinition definition, ITool tool)
        {
            _tools.Add(definition, tool);
        }

        public void Open(ToolDefinition definition)
        {
            // Clicking the tool that is already open does nothing.
            if (definition == CurrentDefinition)
            {
                return;
            }

            ITool next;
            if (!_tools.TryGetValue(definition, out next))
            {
                throw new InvalidOperationException("No tool registered for '" + definition.id + "'.");
            }

            // 1. Close the old tool first, so it cancels its unfinished work.
            if (_current != null)
            {
                _current.Exit();
            }

            // 2. Switch.
            CurrentDefinition = definition;
            _current = next;

            // 3. Open the new tool.
            _current.Enter();

            // 4. Tell the UI.
            if (ToolChanged != null)
            {
                ToolChanged(CurrentDefinition, _current);
            }
        }
    }
}
