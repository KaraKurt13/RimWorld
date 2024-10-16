using Assets.Scripts.Main.Modifiers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeatherModifiers : WorldTileModifierBase
{
    public float SunPower { get; set; }
    
    public float WindPower { get; set; }

    public float Humidity { get; set; }

    public float Temperature { get; set; }

    public override void Apply(WorldTileStats tileStats)
    {
        tileStats.SunPower += SunPower;
        tileStats.WindPower += WindPower;
        tileStats.Humidity += Humidity;
        tileStats.Temperature += Temperature;
    
    }

    public override void Unapply(WorldTileStats tileStats)
    {
        tileStats.SunPower -= SunPower;
        tileStats.WindPower -= WindPower;
        tileStats.Humidity -= Humidity;
        tileStats.Temperature -= Temperature;
    }

    public WeatherModifiers(float sunPower, float windPower, float humidity, float temperature)
    {
        SunPower = sunPower;
        WindPower = windPower;
        Humidity = humidity;
        Temperature = temperature;
    }
}
