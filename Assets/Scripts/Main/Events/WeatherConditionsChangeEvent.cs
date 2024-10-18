using Assets.Scripts.Helpers;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Scripts.Main.Events
{
    public class WeatherConditionsChangeEvent : EventBase
    {
        public override string Name => "Weather change";

        public override EventTypeEnum Type => EventTypeEnum.WeatherConditionsChange;

        public override EventDangerLevel DangerLevel => EventDangerLevel.Caution;

        public override string Description => $"Unknown satelite changed weather in your region. It's {0} now!";

        public WeatherTypeEnum EventWeather;

        public override void Execute()
        {
            Find.WeatherSystem.SetWeather(EventWeather);
            Find.InterfaceController.EventMessagesComponent.DrawEventMessage(this);
        }

        public WeatherConditionsChangeEvent(WeatherTypeEnum weather)
        {
            EventWeather = weather;
        }

        public override string GetDescription()
        {
            return string.Format(Description, EventWeather);
        }
    }
}