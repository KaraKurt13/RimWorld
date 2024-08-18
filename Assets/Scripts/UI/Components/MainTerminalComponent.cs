using Assets.Scripts.Objects.Properties;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Subcomponents;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Assets.Scripts.UI
{
    public class MainTerminalComponent : ComponentBase
    {
        public InfoGraphSubcomponent InfoGraph;

        public GameObject MessagesSection, PowerSection, SignalsSection;

        private MainTerminal _terminal;

        protected override void Draw()
        {
            _terminal = Engine.Player.InteractedThing.Property as MainTerminal;
            InfoGraph.Draw();
        }

        protected override void Refresh()
        {
            
        }

        protected override void Undraw()
        {
            InfoGraph.Undraw();
            UndrawAllSections();
        }

        #region Messages
        public GameObject MessagePrefab;

        public Transform MessagesContainer;

        public MessageContextSubcomponent MessageContextSubcomponent;

        private TerminalMessageSubcomponent _openedMessage;

        public void DrawMessagesSection()
        {
            UndrawAllSections();
            DrawMessagesList();
            MessagesSection.SetActive(true);
        }

        private void UndrawMessagesSection()
        {
            MessageContextSubcomponent.Undraw();
            MessagesSection.SetActive(false);
            UnityHelper.DestroyAllChildren(MessagesContainer);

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
                    MessageContextSubcomponent.DrawMessage(messageObject);
                    mes.OnRead();
                }
                );
            }
        }
        #endregion Messages

        #region Power

        public void DrawPowerSection()
        {
            UndrawAllSections();
            PowerSection.SetActive(true);
        }

        public void UndrawPowerSection()
        {
            PowerSection.SetActive(false);
        }

        #endregion Power

        #region Signals

        public void DrawSignalsSection()
        {
            UndrawAllSections();
            SignalsSection.SetActive(true);
        }

        public void UndrawSignalsSection()
        {
            SignalsSection.SetActive(false);
        }

        #endregion Signals

        private void UndrawAllSections()
        {
            UndrawMessagesSection();
            UndrawPowerSection();
            UndrawSignalsSection();
        }
    }
}