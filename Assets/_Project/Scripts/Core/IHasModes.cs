using System;
using System.Collections.Generic;

namespace Viewer.Core
{
    /// <summary>
    /// A tool with modes, such as Measure. The tool panel builds its mode buttons from this,
    /// without knowing the tool's class.
    /// </summary>
    public interface IHasModes
    {
        IReadOnlyList<ModeDefinition> ModeDefinitions { get; }
        ModeDefinition ActiveModeDefinition { get; }

        /// <summary>The active mode object; the panel checks it for IHasMessage.</summary>
        IActivatable ActiveMode { get; }

        /// <summary>Raised after the new mode has entered.</summary>
        event Action ActiveModeChanged;

        void SelectMode(ModeDefinition mode);
    }
}