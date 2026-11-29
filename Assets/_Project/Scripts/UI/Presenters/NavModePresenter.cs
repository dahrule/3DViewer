using Viewer.Navigation;
using Viewer.UI.Views;

namespace Viewer.UI.Presenters
{
    /// <summary>
    /// Tab click goes to NavigationController; the highlight follows NavigationController.ModeChanged,
    /// so the tabs always show the real state, whoever changed it.
    /// </summary>
    public sealed class NavModePresenter
    {
        public NavModePresenter(NavModeTabsView view, NavigationController navigation)
        {
            view.ModeClicked += navigation.SetMode;
            view.QuickRotateClicked += navigation.RotateModelBy;     
            navigation.ModeChanged += view.SetSelected;
            view.SetSelected(navigation.Mode);
        }
    }
}
