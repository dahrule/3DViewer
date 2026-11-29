using System;
using UnityEngine;
using Viewer.Core;

namespace Viewer.Tools.Measure
{
    /// <summary>The Measure tool's asset: everything a ToolDefinition has, plus its modes.</summary>
    [CreateAssetMenu(menuName = "Viewer/Measure Tool Definition", fileName = "Tool_Measure")]
    public sealed class MeasureToolDefinition : ToolDefinition
    {
        [Tooltip("Mode buttons in the tool panel, top to bottom. The first is the default mode.")]
        public MeasureModeDefinition[] modes = Array.Empty<MeasureModeDefinition>();
    }
}
