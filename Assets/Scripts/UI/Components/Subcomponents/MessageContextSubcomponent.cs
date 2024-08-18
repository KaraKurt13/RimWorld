using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Assets.Scripts.UI.Subcomponents
{
    public class MessageContextSubcomponent : MonoBehaviour
    {
        public TextMeshProUGUI Header, Text;

        private TerminalMessageSubcomponent _openedMessage;

        public void DrawMessage(TerminalMessageSubcomponent message)
        {
            var relatedMessage = message.RelatedMessage;
            Header.text = relatedMessage.Name;
            Text.text = relatedMessage.GetText(); // add params later
            _openedMessage = message;
            relatedMessage.UpdateStatus(MessageStatus.Read);
            message.Update();
            gameObject.SetActive(true);
        }

        public void Undraw()
        {
            gameObject.SetActive(false);
            _openedMessage = null;
        }
    }
}