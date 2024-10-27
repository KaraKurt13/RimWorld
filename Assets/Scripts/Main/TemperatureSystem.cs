using Assets.Scripts.Helpers;
using Assets.Scripts.Main;
using Assets.Scripts.Main.Seasons;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TemperatureSystem
{
    public int AverageTemperture, CurrentTemperature, TargetTemperature;

    public int MinTemperature, MaxTemperature;

    private int _timeOfDayModifier;

    public void Init()
    {
        var stats = Find.CurrentWorld.Stats;
        MinTemperature = stats.MinTemperature;
        MaxTemperature = stats.MaxTemperature;
        AverageTemperture = GetMonthAverageTemperature(Month.May);
        TargetTemperature = AverageTemperture;
        CurrentTemperature = TargetTemperature;
    }

    public void Tick()
    {

    }

    public void UpdateAverageTemperature()
    {

    }

    public void UpdateTimeOfDayModifier(TimeOfDay timeOfDay)
    {
        switch (timeOfDay)
        {
            case TimeOfDay.Morning:
                _timeOfDayModifier = +2;
                break;
            case TimeOfDay.Afternoon:
                _timeOfDayModifier = +10;
                break;
            case TimeOfDay.Evening:
                _timeOfDayModifier = -4;
                break;
            case TimeOfDay.Night:
                _timeOfDayModifier = -8;
                break;
        }
    }

    private int GetMonthAverageTemperature(Month month)
    {
        var monthNum = (int)month;
        float averageTemperature = (MinTemperature + MaxTemperature) / 2f;
        float amplitude = (MaxTemperature - MinTemperature) / 2f;
        float seasonalVariation = Mathf.Cos(2f * Mathf.PI * (monthNum / 12f) - Mathf.PI) * amplitude;

        return Mathf.RoundToInt(averageTemperature + seasonalVariation);
    }
}
