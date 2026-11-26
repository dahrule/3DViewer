using System;

namespace Viewer.Core
{
    /// <summary>
    /// One event that every system with a "starting state" listens to.
    /// Nobody restores anyone else's state: ModelRoot, CameraRig and PivotService
    /// each saved their own start values and put them back when this fires.
    /// </summary>
    public sealed class ViewerReset
    {
        public event Action ResetRequested;

        public void Request() => ResetRequested?.Invoke();
    }
}
