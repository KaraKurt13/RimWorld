using Assets.Scripts.Main;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Main.Weather
{
    public class WeatherType
    {
        public string Name { get; set; }

        public WeatherModifiers Modifiers { get; set; }

        public WeatherTypeEnum Type { get; set; }

        public WeatherParticlesType ParticlesType { get; set; }

        public WeatherRequirements Requirements { get; set; }

        public PrecipitationTypeEnum Precipitation { get; set; }

        public float PrecipitationIntensity { get; set; }

        public bool IsRainy { get; set; }
    }
}