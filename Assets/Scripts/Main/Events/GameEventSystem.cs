using System;
using System.Collections;
using System.Collections.Generic;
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

        }

        public void ExecuteEvent(EventBase gameEvent)
        {
            gameEvent.Execute();
        }

        public EventBase GetRandomEvent()
        {
            return new WeatherConditionsChangeEvent();
        }

        private int _minTicksInterval = TimeController.TicksPerGameHour * 24, _maxTicksInterval = TimeController.TicksPerGameHour * 48;

        private int GetRandomEventInterval()
        {
            return UnityEngine.Random.Range(_minTicksInterval, _maxTicksInterval);
        }
    }
}