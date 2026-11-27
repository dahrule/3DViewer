using Viewer.Core;
using Viewer.Tools;
using Viewer.Tools.Mock;
using Viewer.UI.Views;

namespace Viewer.UI.Presenters
{
    /// <summary>
    /// Decides what the right-hand panel shows for the open tool.
    /// Step 2: a message for mock tools. Step 3 adds the mode buttons for tools with modes (Measure).
    /// </summary>
    public sealed class ToolPanelPresenter
    {
        private readonly MessagePanelView _messagePanel;

        public ToolPanelPresenter(MessagePanelView messagePanel, ToolController tools)
        {
            _messagePanel = messagePanel;
            tools.ToolChanged += OnToolChanged;
            _messagePanel.Hide();
        }

        private void OnToolChanged(ToolDefinition definition, ITool tool)
        {
            if (tool is MockTool mock) _messagePanel.Show(mock.Title, mock.Message);
            else _messagePanel.Hide();
        }
    }
}
