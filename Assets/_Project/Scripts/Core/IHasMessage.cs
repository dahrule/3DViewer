namespace Viewer.Core
{
    /// <summary>Something that wants the message panel to show a title and a message (mock tools and mock modes).</summary>
    public interface IHasMessage
    {
        string Title { get; }
        string Message { get; }
    }
}