using Viewer.Core;
using Viewer.UI.Views;

namespace Viewer.UI.Presenters
{
    /// <summary>Header clicks to services. Step 5 adds applying view presets here.</summary>
    public sealed class HeaderPresenter
    {
        public HeaderPresenter(HeaderView view, ViewerReset reset)
        {
            view.ResetClicked += reset.Request;
        }
    }
}
