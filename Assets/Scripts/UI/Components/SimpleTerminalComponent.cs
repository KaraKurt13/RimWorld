using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Assets.Scripts.UI
{
    public class SimpleTerminalComponent : ComponentBase
    {
        public Transform MessagesContainer;

        public TextMeshProUGUI Header, Text;

        public GameObject MessagePrefab;

        public GameObject MessageContext;

        private List<TerminalMessageSubcomponent> _messages = new();

        private TerminalMessageSubcomponent _openedMessage;

        protected override void Draw()
        {
            var terminal = Engine.Player.InteractedThing.Property as SimpleTerminal;
            foreach (var mes in terminal.Messages)
            {
                var messageObject = Instantiate(MessagePrefab, MessagesContainer).GetComponent<TerminalMessageSubcomponent>();
                messageObject.Name.text = mes.Name;
                messageObject.RelatedMessage = mes;
                messageObject.Button.onClick.AddListener(() =>
                {
                    DrawMessage(messageObject);
                    mes.OnRead();
                }
                );
            }

            gameObject.SetActive(true);
        }

        protected override void Refresh()
        {
            
        }

        protected override void Undraw()
        {
            gameObject.SetActive(false);
            MessageContext.SetActive(false);
            _openedMessage = null;
            UnityHelper.DestroyAllChildren(MessagesContainer);
            _messages.Clear();
        }

        private void DrawMessage(TerminalMessageSubcomponent message)
        {
            var relatedMessage = message.RelatedMessage;
            Header.text = relatedMessage.Name;
            Text.text = relatedMessage.GetText(); // add params later
            _openedMessage = message;
            relatedMessage.UpdateStatus(MessageStatus.Read);
            message.Update();
            MessageContext.SetActive(true);
        }
    }
}