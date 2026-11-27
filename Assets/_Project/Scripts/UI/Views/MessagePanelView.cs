using TMPro;
using UnityEngine;

namespace Viewer.UI.Views
{
    /// <summary>The mock UI for unbuilt tools: a card with a title and a message.</summary>
    public sealed class MessagePanelView : MonoBehaviour
    {
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text message;

        public void Show(string titleText, string messageText)
        {
            title.text = titleText;
            message.text = messageText;
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
