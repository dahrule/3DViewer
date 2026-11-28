using Viewer.Core;

namespace Viewer.Tools.Measure
{
    /// <summary>
    /// One mode of the Measure tool (Custom, Running, Point, ...): a lifecycle plus pointer events.
    /// MeasureTool holds them in an ActiveSlot and forwards every pointer event to the active one.
    /// </summary>
    public interface IMeasureMode : IActivatable, IPointerHandler
    {
    }
}