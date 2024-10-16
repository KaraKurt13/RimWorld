using Assets.Scripts.Helpers;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.Main.Events
{
    public class GameEventSystem
    {
        public int TicksForNextEvent;

        public void Tick()
        {
            TicksForNextEvent--;
            if (TicksForNextEvent <= 0)
            {
                GetRandomEvent().Execute();
                TicksForNextEvent = GetRandomEventInterval();
            }
        }

        public void ExecuteStartEvents()
        {
            var randomWeather = DataLibrary.WeatherTypes.Values
                .Where(t => t.Requirements == null || t.Requirements.IsFulfilled())
                .ToList()
                .Random().Type;
            var start1 = new WeatherConditionsChangeEvent(randomWeather);
            var start2 = new FallingDebrisEvent();
            start1.Execute();
            start2.Execute();
            TicksForNextEvent = GetRandomEventInterval();
        }

        public void ExecuteEvent(EventBase gameEvent)
        {
            gameEvent.Execute();
        }

        public EventBase GetRandomEvent()
        {
            var randomWeather = DataLibrary.WeatherTypes.Values
                .Where(t => t.Requirements == null || t.Requirements.IsFulfilled())
                .ToList()
                .Random().Type;
            return new WeatherConditionsChangeEvent(randomWeather);
        }

        private int _minTicksInterval = TimeController.TicksPerGameHour * 24, _maxTicksInterval = TimeController.TicksPerGameHour * 48;

        private int GetRandomEventInterval()
        {
            return UnityEngine.Random.Range(_minTicksInterval, _maxTicksInterval);
        }
    }
}