using UnityEngine;
using Viewer.Core;

namespace Viewer.Tools.Measure
{
    /// <summary>Marks the mode that gets the real CustomDimensionMode. No extra data; the type is the meaning.</summary>
    [CreateAssetMenu(menuName = "Viewer/Custom Mode Definition", fileName = "Mode_Custom")]
    public sealed class CustomModeDefinition : MeasureModeDefinition
    {
        [Tooltip("The prefab created for each measurement: line, end dots (and label from step c).")]
        public MeasurementVisual visualPrefab;
    }
}