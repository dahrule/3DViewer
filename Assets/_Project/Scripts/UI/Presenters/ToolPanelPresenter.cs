using Viewer.Core;
using Viewer.Tools;
using Viewer.UI.Views;

namespace Viewer.UI.Presenters
{
    /// <summary>
    /// Decides what the right-hand side shows for the open tool:
    /// - a tool with modes (IHasModes) gets the mode panel, highlight following the active mode;
    /// - anything with a message (IHasMessage) gets the message panel: the active mode's message
    ///   first, otherwise the tool's own.
    /// It only knows the interfaces, never MeasureTool or the mock classes.
    /// </summary>
    public sealed class ToolPanelPresenter
    {
        private readonly ToolPanelView _panel;
        private readonly MessagePanelView _messagePanel;
        private ITool _tool;
        private IHasModes _modesTool;

        public ToolPanelPresenter(ToolPanelView panel, MessagePanelView messagePanel, ToolController tools)
        {
            _panel = panel;
            _messagePanel = messagePanel;

            _panel.ModeClicked += mode => _modesTool?.SelectMode(mode);
            tools.ToolChanged += OnToolChanged;

            _panel.Hide();
            _messagePanel.Hide();
        }

        private void OnToolChanged(ToolDefinition definition, ITool tool)
        {
            // Stop listening to the previous tool's modes, or its events would still update this panel.
            if (_modesTool != null) _modesTool.ActiveModeChanged -= Refresh;

            _tool = tool;
            _modesTool = tool as IHasModes;

            if (_modesTool != null)
            {
                _panel.Build(_modesTool.ModeDefinitions);
                _panel.Show();
                _modesTool.ActiveModeChanged += Refresh;
            }
            else
            {
                _panel.Hide();
            }

            // The tool has already entered (and picked its first mode), so read the current state now.
            Refresh();
        }

        private void Refresh()
        {
            if (_modesTool != null) _panel.SetSelected(_modesTool.ActiveModeDefinition);

            var source = _modesTool?.ActiveMode as IHasMessage ?? _tool as IHasMessage;
            if (source != null) _messagePanel.Show(source.Title, source.Message);
            else _messagePanel.Hide();
        }
    }
}