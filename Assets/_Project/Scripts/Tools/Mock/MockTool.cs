using UnityEngine;
using Viewer.Core;

namespace Viewer.Tools.Mock
{
    /// <summary>
    /// Stands in for every rail tool that isn't built. It has no unfinished state, and it never
    /// consumes a press, so the user can still pan, rotate and zoom while it is open.
    /// The logs make the tool lifecycle and the input routing visible in the Console.
    /// </summary>
    public sealed class MockTool : ITool, IHasMessage
    {
        private readonly string _logPrefix;

        public string Title { get; }
        public string Message { get; }

        public MockTool(ToolDefinition definition)
        {
            Title = definition.label;
            Message = $"{definition.label} is not part of this demo. Only the Measure tool works.";
            _logPrefix = $"[MockTool:{definition.label}]";
        }

        // Called by ActiveSlot when this tool opens. A mock has nothing to set up.
        public void Enter() => Debug.Log($"{_logPrefix} Enter: tool opened");

        // Called by ActiveSlot before another tool opens. A mock has no unfinished work to cancel.
        public void Exit() => Debug.Log($"{_logPrefix} Exit: tool closed, nothing to cancel");

/// <summary>
/// The return value decides who owns this press-drag-release gesture:
/// true = this tool owns it (InputRouter sends it Drag and Up; navigation gets nothing),
/// false = navigation owns it (the model pans or rotates; this tool hears nothing until the next press).
/// A mock never wants a gesture, so it always returns false and the user can still navigate.
/// </summary>
        public bool OnPointerDown(Vector2 screenPosition)
        {
            Debug.Log($"{_logPrefix} OnPointerDown at {screenPosition}: not consumed, navigation gets the gesture");
            return false;
        }

        // InputRouter only calls these for gestures the tool owns. A mock never owns one,
        // so these logs should never appear. If they do, the routing is broken.
        public void OnPointerDrag(Vector2 screenPosition) =>
            Debug.LogWarning($"{_logPrefix} OnPointerDrag: unexpected, a mock never owns a gesture");

        public void OnPointerUp(Vector2 screenPosition) =>
            Debug.LogWarning($"{_logPrefix} OnPointerUp: unexpected, a mock never owns a gesture");

        // Not logged: it runs every frame the mouse moves and would flood the Console.
        public void OnPointerMove(Vector2 screenPosition) { }
    }
}
