using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Main.Weather
{
    public enum WeatherTypeEnum
    {
        Sunny,
        Cloudy,
        Rain,
        Storm,
        Snow,
        SnowStorm,
        Fog,
        Tornado,
        AcidRain,
    }

    public static class WeatherDangerLevels 
    {
        public static readonly WeatherTypeEnum[] All = new WeatherTypeEnum[]
        {
            WeatherTypeEnum.Sunny,
            WeatherTypeEnum.Cloudy,
            WeatherTypeEnum.Rain,
            WeatherTypeEnum.Storm,
            WeatherTypeEnum.Snow,
            WeatherTypeEnum.SnowStorm,
            WeatherTypeEnum.Fog,
            WeatherTypeEnum.Tornado,
            WeatherTypeEnum.AcidRain
        };

        public static readonly WeatherTypeEnum[] Safe = new WeatherTypeEnum[]
        {
            WeatherTypeEnum.Snow,
            WeatherTypeEnum.Cloudy
        };

        public static readonly WeatherTypeEnum[] Caution = new WeatherTypeEnum[]
        {
            WeatherTypeEnum.Rain,
            WeatherTypeEnum.Snow,
            WeatherTypeEnum.Fog
        };

        public static readonly WeatherTypeEnum[] Dangerous = new WeatherTypeEnum[]
        {
            WeatherTypeEnum.Storm,
            WeatherTypeEnum.SnowStorm
        };

        public static readonly WeatherTypeEnum[] Critical = new WeatherTypeEnum[]
        {
            WeatherTypeEnum.Tornado,
            WeatherTypeEnum.AcidRain
        };
    }
}