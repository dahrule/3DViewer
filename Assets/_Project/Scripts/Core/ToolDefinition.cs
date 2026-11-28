using UnityEngine;

namespace Viewer.Core
{
    /// <summary>
    /// Data only: what the rail shows for a tool. The behaviour is registered against this asset in
    /// ViewerBootstrap. The asset itself is the key (not the id string), so a typo can't silently
    /// turn a real tool into a mock.
    /// </summary>
    [CreateAssetMenu(menuName = "Viewer/Tool Definition", fileName = "Tool_")]
    public sealed class ToolDefinition : ScriptableObject
    {
       [Tooltip("Readable name for logs and object names. Never used to find the behaviour.")]
        public string id;

        public string label;
        public Sprite icon;
    }
}
