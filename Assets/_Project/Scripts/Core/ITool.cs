namespace Viewer.Core
{
    /// <summary>
    /// A tool from the left rail: a lifecycle (Enter/Exit) plus pointer events.
    /// Plain C#; it gets its dependencies through its constructor.
    /// </summary>
    public interface ITool : IActivatable, IPointerHandler
    {
    }
}