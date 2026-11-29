using UnityEngine;

namespace Viewer.Core
{
    /// <summary>
    /// What the tool panel needs from any mode: an id, a label and an icon.
    /// Abstract: every mode asset belongs to a tool through a subclass (e.g. MeasureModeDefinition).
    /// </summary>
    public abstract class ModeDefinition : ScriptableObject
    {
        [Tooltip("Readable name for logs and object names. Never used to find the behaviour.")]
        public string id;

        public string label;
        public Sprite icon;
    }
}