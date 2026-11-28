using UnityEngine;

namespace Viewer.Core
{
    /// <summary>
    /// Data only: what the tool panel shows for one mode of a tool (e.g. Measure → Custom, Angle).
    /// Code finds this mode's behaviour by the asset itself (dragged into the bootstrap),
/// never by the id string.
    /// </summary>
    [CreateAssetMenu(menuName = "Viewer/Mode Definition", fileName = "Mode_")]
    public sealed class ModeDefinition : ScriptableObject
    {
          [Tooltip("Readable name for logs and object names. Never used to find the behaviour.")]
        public string id;

        public string label;
        public Sprite icon;
    }
}