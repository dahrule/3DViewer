using System;

namespace Viewer.Core
{
    /// <summary>
    /// The rule "only one active at a time; switching runs Exit on the old one, then Enter on the new one"
    /// written once. A class holds one as a field (composition): ToolController for tools,
    /// MeasureTool for measure modes in Step 3.
    /// </summary>
    public sealed class ActiveSlot<T> where T : class, IActivatable
    {
        public T Current { get; private set; }

        /// <summary>Raised after the new item has entered. Null means nothing is active.</summary>
        public event Action<T> Changed;

        public void Activate(T next)
        {
            if (ReferenceEquals(next, Current)) return;

            // Exit first, so the old item cancels its unfinished work before the new one starts.
            Current?.Exit();
            Current = next;
            Current?.Enter();

            Changed?.Invoke(Current);
        }

        public void Deactivate() => Activate(null);
    }
}
