using System.Collections.Generic;
using Viewer.Core;
using Viewer.Tools;
using Viewer.UI.Views;

namespace Viewer.UI.Presenters
{
    /// <summary>
    /// Rail click opens the tool; the highlight follows ToolController.ToolChanged, so the rail
    /// shows which tool is really open, not just which button was last clicked.
    /// </summary>
    public sealed class ToolRailPresenter
    {
        public ToolRailPresenter(ToolRailView view, ToolController tools, IReadOnlyList<ToolDefinition> definitions)
        {
            view.Build(definitions);
            view.ToolClicked += tools.Open;
            tools.ToolChanged += (definition, _) => view.SetSelected(definition);
            view.SetSelected(tools.CurrentDefinition);
        }
    }
}
