namespace Viewer.Core
{
    /// <summary>
    /// Anything that can be the one active item in an ActiveSlot: tools now, measure modes in Step 3.
    /// </summary>
    public interface IActivatable
    {
        void Enter();

        /// <summary>Cancels unfinished work. Finished work stays.</summary>
        void Exit();
    }
}
