using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using TMPro;
using Assets.Scripts.Helpers;
using System.Text;
using Assets.Scripts.Main.Seasons;

namespace Assets.Scripts.Main
{
    public class TimeController : MonoBehaviour
    {
        public Engine Engine;

        public Light2D GlobalLight;

        public TextMeshProUGUI TimeText, WeatherText; // Temp, later add special component

        public static int TicksPerSecond = 50, TicksPerGameHour = TicksPerSecond * 60;

        public int CurrentTickTime = 0;

        public static int TotalTicksPerDay = TicksPerGameHour * 24;

        public TimeOfDay CurrentTimeOfDay;

        public Calendar Calendar;

        private Dictionary<TimeOfDay, (int startTick, int endTick)> _timeOfDayRanges;

        private Dictionary<(int startTick, int endTick), (Color startColor, Color endColor)> _lightColors;

        private Dictionary<TimeOfDay, Color> _timeOfDayColors;

        // 1 hour = 45 sec

        public void Init()
        {
            _timeOfDayRanges = new()
            {
                { TimeOfDay.Morning, ((6 * TicksPerGameHour) + 1, 12 * TicksPerGameHour) },
                { TimeOfDay.Afternoon, ((12 * TicksPerGameHour) + 1, TicksPerGameHour * 18) },
                { TimeOfDay.Evening, ((TicksPerGameHour * 18) + 1, TicksPerGameHour * 21 ) },
                { TimeOfDay.Night, ((TicksPerGameHour * 21) + 1, 6 * TicksPerGameHour) }

            };

            _timeOfDayColors = new()
            {
                { TimeOfDay.Morning, new Color32(255, 168, 136, 255) },
                { TimeOfDay.Afternoon, new Color32(255, 255, 255, 255) },
                { TimeOfDay.Evening, new Color32(96, 78, 59, 255) },
                { TimeOfDay.Night, new Color32(28 , 30 ,39, 255) },
            };

            _lightColors = new()
            {
                { (5 * TicksPerGameHour, 6 * TicksPerGameHour), (_timeOfDayColors[TimeOfDay.Night], _timeOfDayColors[TimeOfDay.Morning]) },
                { (10 * TicksPerGameHour, 12 * TicksPerGameHour), (_timeOfDayColors[TimeOfDay.Morning], _timeOfDayColors[TimeOfDay.Afternoon]) },
                { (16 * TicksPerGameHour, 18 * TicksPerGameHour), (_timeOfDayColors[TimeOfDay.Afternoon], _timeOfDayColors[TimeOfDay.Evening]) },
                { (20 * TicksPerGameHour, 22 * TicksPerGameHour), (_timeOfDayColors[TimeOfDay.Evening], _timeOfDayColors[TimeOfDay.Night]) },
            };
            SetTime((int)((5.9f * TicksPerGameHour)));
            Calendar = new();
            InitLightColorUpdate();
        }

        public void Tick()
        {
            CurrentTickTime++;
            if (CurrentTickTime == TotalTicksPerDay)
            { 
                CurrentTickTime = 0;
                Calendar.AdvanceDay();
            }

            if (TimeOfDayChanged()) OnTimeOfDayChange();
            LightColorUpdate();
            TimeText.text = GetTimeString();
            UpdateWeatherStats();
        }

        //temp
        StringBuilder _builder = new();
        private void UpdateWeatherStats()
        {
            var stats = Find.CurrentWorld.Stats;
            _builder.Clear();
            _builder.AppendLine($"Weather: {Find.WeatherSystem.CurrentWeather.Name}");
            _builder.AppendLine($"Sun power: {stats.SunPower}");
            _builder.AppendLine($"Wind power: {stats.WindPower}");
            _builder.AppendLine($"Humidity: {stats.Humidity}");
            _builder.AppendLine($"Temperature: {stats.Temperature}");
            _builder.AppendLine($"Rainy: {Find.WeatherSystem.CurrentWeather.IsRainy}");
            _builder.AppendLine(Calendar.ToString());
            WeatherText.text = _builder.ToString();
            
        }

        private void OnTimeOfDayChange()
        {
            Engine.TimeOfDayUpdate(CurrentTimeOfDay);
            Find.TemperatureSystem.UpdateTimeOfDayModifier(CurrentTimeOfDay);
        }

        public string GetTimeString()
        {
            return CurrentTimeOfDay.ToString() + "\n" + TicksToTime(CurrentTickTime);
        }

        public void SetTime(TimeOfDay time)
        {
            var startTime = _timeOfDayRanges[time].startTick;
            CurrentTickTime = startTime;
            CurrentTimeOfDay = time;
        }

        public void SetTime(int tickTime)
        {
            CurrentTimeOfDay = tickTime <= 6 * TicksPerGameHour || tickTime >= ((TicksPerGameHour * 21) + 1) ? 
                CurrentTimeOfDay = TimeOfDay.Night 
                : _timeOfDayRanges.First(t => tickTime >= t.Value.startTick && tickTime <= t.Value.endTick).Key;
            CurrentTickTime = tickTime;

        }

        private bool TimeOfDayChanged()
        {
            var newCycle = _timeOfDayRanges.FirstOrDefault(t => t.Value.startTick == CurrentTickTime);
            if (newCycle.Key != TimeOfDay.None)
            {
                CurrentTimeOfDay = newCycle.Key;
                return true;
            }
            return false;
        }

        private KeyValuePair<(int startTick, int endTick), (Color startColor, Color endColor)>? _currentLigthUpdate;

        private void LightColorUpdate()
        {
            if (_currentLigthUpdate != null)
            {
                float normalized = ((float)CurrentTickTime - (float)_currentLigthUpdate.Value.Key.startTick) / ((float)_currentLigthUpdate.Value.Key.endTick - (float)_currentLigthUpdate.Value.Key.startTick);

                GlobalLight.color = Color.Lerp(_currentLigthUpdate.Value.Value.startColor, _currentLigthUpdate.Value.Value.endColor, normalized);
                if (CurrentTickTime == _currentLigthUpdate.Value.Key.endTick) _currentLigthUpdate = null;
                return;
            }

            var newLight = _lightColors
            .Select(t => (KeyValuePair<(int startTick, int endTick), (Color startColor, Color endColor)>?)t)
            .FirstOrDefault(t => t.Value.Key.startTick == CurrentTickTime);

            if (newLight == null) return;

            _currentLigthUpdate = newLight;
        }

        private Color SmoothLerpColor(Color a, Color b,  float t)
        {
            t = Mathf.SmoothStep(0f, 1f, t);
            return Color.Lerp(a, b, t);
        }

        private void InitLightColorUpdate()
        {
            GlobalLight.color = _timeOfDayColors[CurrentTimeOfDay];
            var currentLightUpdate = _lightColors.
                Select(t => (KeyValuePair<(int startTick, int endTick), (Color startColor, Color endColor)>?)t)
                .FirstOrDefault(t => CurrentTickTime >= t.Value.Key.startTick && CurrentTickTime < t.Value.Key.endTick);
            if (currentLightUpdate == null) return;
            _currentLigthUpdate = currentLightUpdate;
            LightColorUpdate();
        }

        private string TicksToTime(float ticks)
        {
            var hours = Mathf.FloorToInt((ticks / TicksPerGameHour) % 24);
            var minutes = Mathf.FloorToInt((ticks / TicksPerSecond) % 60);
            return $"{hours:D2}:{minutes:D2}";
        }

        #region Static
        public static int SecondsToTicks(float seconds)
        {
            return Mathf.CeilToInt(seconds * TicksPerSecond);
        }

        public static float TicksToSeconds(int ticks)
        {
            return ticks / (float)TicksPerSecond;
        }
        #endregion Static
    }
}