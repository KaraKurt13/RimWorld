using Assets.Scripts.Helpers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Scripts.Main.Events
{
    public class WeatherConditionsChangeEvent : EventBase
    {
        public override string Name => "Weather change";

        public override EventTypeEnum Type => EventTypeEnum.WeatherConditionsChange;

        public override EventDangerLevel DangerLevel => EventDangerLevel.Caution;

        public override void Execute()
        {
            Debug.Log("Weather change!");
            Find.InterfaceController.EventMessagesComponent.DrawEventMessage(this);
        }
    }
}