using Assets.Scripts.Objects.Properties;
using Assets.Scripts.UI.Subcomponents;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Assets.Scripts.UI
{
    public class SimpleTerminalComponent : ComponentBase
    {
        public Transform MessagesContainer;

        public GameObject MessagePrefab;

        public GameObject MessageContext;

        public MessageContextSubcomponent MessageSectionSubcomponent;

        private List<TerminalMessageSubcomponent> _messages = new();

        private TerminalMessageSubcomponent _openedMessage;

        private SimpleTerminal _terminal;

        protected override void Draw()
        {
            _terminal = Engine.Player.InteractedThing.Property as SimpleTerminal;
            DrawMessagesList();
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

        private void DrawMessagesList()
        {
            foreach (var mes in _terminal.Messages)
            {
                var messageObject = Instantiate(MessagePrefab, MessagesContainer).GetComponent<TerminalMessageSubcomponent>();
                messageObject.Name.text = mes.Name;
                messageObject.RelatedMessage = mes;
                messageObject.Button.onClick.AddListener(() =>
                {
                    MessageSectionSubcomponent.DrawMessage(messageObject);
                    mes.OnRead();
                }
                );
            }
        }
    }
}