using Assets.Scripts.Main;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeatherType
{
    public string Name { get; set; }

    public float SunModifier { get; set; }

    public float TemperatureModifier { get; set; }

    public float WindSpeed { get; set; }

    public WeatherTypeEnum Type { get; set; }

    public WeatherParticlesType ParticlesType { get; set; }

    public WeatherRequirements Requirements { get; set; }

    public bool IsRainy { get; set; }
}
