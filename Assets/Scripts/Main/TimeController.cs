using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Assets.Scripts.Main
{
    public class TimeController : MonoBehaviour
    {
        public Engine Engine;

        public Light2D GlobalLight;

        public int TicksPerSecond, TicksPerGameHour;

        public int CurrentTickTime = 0;

        public int TotalTicksPerDay;

        public TimeOfDay CurrentTimeOfDay;

        // Total = 86400
        private Dictionary<TimeOfDay, (int startTick, int endTick)> _timeOfDayRanges;

        // 1 hour = 45 sec

        public void Init()
        {
            TicksPerSecond = 50;
            TicksPerGameHour = TicksPerSecond * 60;
            TotalTicksPerDay = TicksPerGameHour * 24;
            _timeOfDayRanges = new()
            {
                { TimeOfDay.Morning, ((6 * TicksPerGameHour) + 1, 12 * TicksPerGameHour) },
                { TimeOfDay.Afternoon, ((12 * TicksPerGameHour) + 1, TicksPerGameHour * 18) },
                { TimeOfDay.Evening, ((TicksPerGameHour * 18) + 1, TicksPerGameHour * 21 ) },
                { TimeOfDay.Night, ((TicksPerGameHour * 21) + 1, 6 * TicksPerGameHour) }

            };

            SetTime(TimeOfDay.Night);
        }

        private void FixedUpdate()
        {
            Tick();
        }

        private void Tick()
        {
            CurrentTickTime++;
            if (CurrentTickTime == TotalTicksPerDay) CurrentTickTime = 0;
            DayCycleChanged();
            Debug.Log(CurrentTimeOfDay + " _ " + TicksToTime(CurrentTickTime) + " _ " + CurrentTickTime);
        }

        public void SetTime(TimeOfDay time)
        {
            var startTime = _timeOfDayRanges[time].startTick;
            CurrentTickTime = startTime;
            CurrentTimeOfDay = time;
        }

        private bool DayCycleChanged()
        {
            var newCycle = _timeOfDayRanges.FirstOrDefault(t => t.Value.startTick == CurrentTickTime);
            if (newCycle.Key != TimeOfDay.None)
            {
                CurrentTimeOfDay = newCycle.Key;
                return true;
            }
            return false;

        }

        private string TicksToTime(float ticks)
        {
            var hours = Mathf.FloorToInt((ticks / TicksPerGameHour) % 24);
            var minutes = Mathf.FloorToInt((ticks / TicksPerSecond) % 60);
            return $"{hours:D2}:{minutes:D2}";
        }
    }
}