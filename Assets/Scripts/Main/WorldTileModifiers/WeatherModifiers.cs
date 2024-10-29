using Assets.Scripts.Helpers;
using Assets.Scripts.Main.Modifiers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeatherModifiers : WorldTileModifierBase
{
    public float SunPower { get; set; } = 0;

    public float WindPower { get; set; } = 0;

    public float Humidity { get; set; } = 0;

    public int Temperature { get; set; } = 0;

    public override void Apply()
    {
        var tileStats = Find.CurrentWorld.Stats;
        tileStats.SunPower += SunPower;
        tileStats.WindPower += WindPower;
        tileStats.Humidity += Humidity;
        Debug.Log(Temperature);
        Find.TemperatureSystem.UpdateWeatherModifier(Temperature);
    }

    public override void Unapply()
    {
        var tileStats = Find.CurrentWorld.Stats;
        tileStats.SunPower -= SunPower;
        tileStats.WindPower -= WindPower;
        tileStats.Humidity -= Humidity;
        Find.TemperatureSystem.UpdateWeatherModifier(-Temperature);
    }

    public WeatherModifiers(float sunPower, float windPower, float humidity, int temperature)
    {
        SunPower = sunPower;
        WindPower = windPower;
        Humidity = humidity;
        Temperature = temperature;
    }
}
