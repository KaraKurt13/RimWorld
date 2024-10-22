using Assets.Scripts.Helpers;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.Main
{
    public class WeatherSystem : MonoBehaviour
    {
        public WeatherType CurrentWeather { get; private set; }

        public ParticleSystem RainParticles, SnowParticles, FogParticles;

        private Dictionary<WeatherParticlesType, ParticleSystem> _weatherParticles;

        private void Awake()
        {
            _weatherParticles = new()
            {
                { WeatherParticlesType.Rain, RainParticles },
                { WeatherParticlesType.Snow, SnowParticles },
                { WeatherParticlesType.Fog, FogParticles },
            };
        }

        public int TicksForNextWeatherUpdate = 1;
        private int _minTicksForWeatherUpdate = TimeController.TicksPerGameHour * 24, _maxTicksForWeatherUpdate = TimeController.TicksPerGameHour * 96;

        public void Tick()
        {
            TicksForNextWeatherUpdate--;
            if (TicksForNextWeatherUpdate <= 0)
            {
                UpdateWeather();
                TicksForNextWeatherUpdate = Random.Range(_minTicksForWeatherUpdate, _maxTicksForWeatherUpdate);
            }
        }

        public void Init()
        {
            var rainShape = RainParticles.shape;
            var snowShape = SnowParticles.shape;
            rainShape.scale = Find.Engine.Terrain._ground.localBounds.size;
            snowShape.scale = Find.Engine.Terrain._ground.localBounds.size;
            RainParticles.transform.localPosition = Find.Engine.Terrain._ground.cellBounds.center * Constants.TileSize;
            SnowParticles.transform.localPosition = Find.Engine.Terrain._ground.cellBounds.center * Constants.TileSize;

            CurrentWeather = DataLibrary.WeatherTypes[WeatherTypeEnum.Sunny];
            TicksForNextWeatherUpdate = Random.Range(_minTicksForWeatherUpdate, _maxTicksForWeatherUpdate);
        }

        private void UpdateWeather()
        {
            var possibleWeathers = DataLibrary.WeatherTypes.Values
                .Where(t => t.Requirements == null || t.Requirements.IsFulfilled())
                .ToList();
            var newWeather = possibleWeathers.Random();
            SetWeather(newWeather.Type);
        }

        public void SetWeather(WeatherTypeEnum weather)
        {
            if (weather == CurrentWeather?.Type) return;
            CurrentWeather.Modifiers?.Unapply();
            if (_weatherParticles.TryGetValue(CurrentWeather.ParticlesType, out var currentSystem))
            {
                StartCoroutine(StopParticleSystem(currentSystem));
            }
            CurrentWeather = DataLibrary.WeatherTypes[weather];
            CurrentWeather.Modifiers?.Apply();
            UpdateWeatherParticles();
        }

        private void UpdateWeatherParticles()
        {
            if (!_weatherParticles.TryGetValue(CurrentWeather.ParticlesType, out var particleSystem)) return;
            particleSystem.Play();
            particleSystem.gameObject.SetActive(true);
        }

        private void DisableAllParticles()
        {
            RainParticles.Stop();
            RainParticles.gameObject.SetActive(false);
            SnowParticles.Stop();
            SnowParticles.gameObject.SetActive(false);
        }

        private IEnumerator StopParticleSystem(ParticleSystem system)
        {
            system.Stop();
            while (system.IsAlive())
            {
                yield return null;
            }
            system.gameObject.SetActive(false);
        }
    }
}