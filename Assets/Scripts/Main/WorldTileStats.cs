using Assets.Scripts.Helpers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldTileStats
{
    private float _sunPower = 0;
    public float SunPower
    {
        get 
        {
            if (this._sunPower < 0)
            {
                return 0;
            }
            if (this._sunPower > 1)
            {
                return 1;
            }
            return this._sunPower;
        }
        set
        {
            _sunPower = value;
        }
    }

    private float _windPower = 0;
    public float WindPower 
    {
        get 
        {
            if (this._windPower < 0)
            {
                return 0;
            }
            if (this._windPower > 3)
            {
                return 3;
            }

            return this._windPower;
        }
        set
        {
            _windPower = value;
        }
    }

    private float _humidity = 0;
    public float Humidity 
    {
        get 
        { 
            if (this._humidity < 0)
            {
                return 0;
            }
            if (this._humidity > 2)
            {
                return 2;
            }
            return this._humidity;
        }
        set
        {
            _humidity = value;
        } 
    }

    public float Temperature => Find.TemperatureSystem.CurrentTemperature;

    public int MinTemperature { get; set; }

    public int MaxTemperature { get; set; }

    public BiomeTypeEnum BiomeType { get; set; }

}
