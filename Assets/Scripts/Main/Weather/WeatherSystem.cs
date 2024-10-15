using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Main
{
    public class WeatherSystem : MonoBehaviour
    {
        public WeatherTypeEnum CurrentWeather { get; private set; }

        public ParticleSystem RainParticles, SnowParticles;

        public void SetWeather(WeatherTypeEnum weather)
        {
            if (weather == CurrentWeather) return;

            var currentSystem = GetActualParticleSystem();
            if (currentSystem != null)
            {
                StartCoroutine(StopParticleSystem(currentSystem));
            }
            CurrentWeather = weather;
            UpdateWeatherParticles();
        }

        private void UpdateWeatherParticles()
        {
            switch (CurrentWeather)
            {
                case WeatherTypeEnum.Sunny:
                    DisableAllParticles();
                    break;
                case WeatherTypeEnum.Cloudy:
                    break;
                case WeatherTypeEnum.Rain:
                    RainParticles.gameObject.SetActive(true);
                    RainParticles.Play();
                    break;
                case WeatherTypeEnum.Storm:
                    RainParticles.gameObject.SetActive(true);
                    RainParticles.Play();
                    break;
                case WeatherTypeEnum.Snow:
                    SnowParticles.gameObject.SetActive(true);
                    SnowParticles.Play();
                    break;
                case WeatherTypeEnum.SnowStorm:
                    SnowParticles.gameObject.SetActive(true);
                    SnowParticles.Play();
                    break;
                case WeatherTypeEnum.Fog:
                    break;
            }
        }

        private ParticleSystem GetActualParticleSystem()
        {
            switch (CurrentWeather)
            {
                case WeatherTypeEnum.Rain:
                    return RainParticles;
                case WeatherTypeEnum.Storm:
                    return RainParticles;
                case WeatherTypeEnum.Snow:
                    return SnowParticles;
                case WeatherTypeEnum.SnowStorm:
                    return SnowParticles;
            }
            return null;
        }

        private void DisableAllParticles()
        {
            RainParticles.gameObject.SetActive(false);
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