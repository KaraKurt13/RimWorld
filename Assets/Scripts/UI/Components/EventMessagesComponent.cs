using Assets.Scripts.Main.Events;
using Assets.Scripts.UI.Subcomponents;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.UI
{
    public class EventMessagesComponent : MonoBehaviour
    {
        public Transform MessagesContainer;

        public GameObject MessagePrefab;

        public void DrawEventMessage(EventBase gameEvent)
        {
            var message = Instantiate(MessagePrefab, MessagesContainer).GetComponent<EventMessageSubcomponent>();
            message.SetEventDangerColor(gameEvent.DangerLevel);
            message.Button.onClick.AddListener(() => 
            {
                InspectWindow.Instance.Draw(gameEvent.Name, gameEvent.GetDescription(), "", gameEvent.EventTile);
                Destroy(message.gameObject);
            });
        }
    }
}