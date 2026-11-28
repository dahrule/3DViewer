using UnityEngine;
using Viewer.Core;

namespace Viewer.Tools.Measure
{
    /// <summary>
    /// Stands in for every measure mode that isn't built. Like MockTool one level up:
    /// no unfinished state, never consumes a press, and has a message for the message panel.
    /// </summary>
    public sealed class MockMeasureMode : IMeasureMode, IHasMessage
    {
        private readonly string _logPrefix;

        public string Title { get; }
        public string Message { get; }

        public MockMeasureMode(ModeDefinition definition)
        {
            Title = definition.label;
            Message = $"{definition.label} is not part of this demo. Only Custom works.";
            _logPrefix = $"[MockMeasureMode:{definition.label}]";
        }

        public void Enter() => Debug.Log($"{_logPrefix} Enter: mode selected");
        public void Exit() => Debug.Log($"{_logPrefix} Exit: mode left, nothing to cancel");

        /// <summary>Never owns a gesture, so pan, rotate and zoom still work in this mode.</summary>
        public bool OnPointerDown(Vector2 screenPosition) => false;

        public void OnPointerDrag(Vector2 screenPosition) { }
        public void OnPointerUp(Vector2 screenPosition) { }
        public void OnPointerMove(Vector2 screenPosition) { }
    }
}