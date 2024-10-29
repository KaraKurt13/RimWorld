using Assets.Scripts.Helpers;
using Assets.Scripts.Main;
using Assets.Scripts.Main.Seasons;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TemperatureSystem
{
    // Displays average temperature of current month
    public int AverageTemperature { get; private set; }

    // Displays current temperature
    public int CurrentTemperature { get; private set; }
    
    // Displays temperature, modified by different factors like weather, time of day etc.
    public int TargetTemperature 
    { 
        get 
        {
            return AverageTemperature + _timeOfDayModifier + _weatherModifier; 
        } 
        private set { } 
    }

    public int MinTemperature, MaxTemperature;

    private int _timeOfDayModifier, _weatherModifier = 0;

    public void Init()
    {
        var stats = Find.CurrentWorld.Stats;
        MinTemperature = stats.MinTemperature;
        MaxTemperature = stats.MaxTemperature;
        AverageTemperature = GetMonthAverageTemperature(Find.TimeController.Calendar.CurrentMonth);
        CurrentTemperature = TargetTemperature;

        foreach (var room in Find.Engine.Rooms)
        {
            // update temperatureZone
        }
    }

    private int _ticksTillTemperatureChange;

    public void Tick()
    {
        Debug.Log($"Modifiers | weather: {_weatherModifier} | time of day: {_timeOfDayModifier}");
        Debug.Log(CurrentTemperature + " | " + TargetTemperature);

        if (CurrentTemperature != TargetTemperature)
        {
            _ticksTillTemperatureChange--;
            if (_ticksTillTemperatureChange <= 0)
            {
                CurrentToTargetUpdate();
                _ticksTillTemperatureChange = UnityEngine.Random.Range(_minTicks, _maxTicks);
            }
        }
    }

    private int _minTicks = TimeController.TicksPerSecond * 4;
    private int _maxTicks = TimeController.TicksPerSecond * 8;

    private void CurrentToTargetUpdate()
    {
        if (CurrentTemperature < TargetTemperature) 
            CurrentTemperature++;
        else 
            CurrentTemperature--;
    }

    public void UpdateAverageTemperature()
    {
        var currentMonth = Find.TimeController.Calendar.CurrentMonth;
        AverageTemperature = GetMonthAverageTemperature(currentMonth);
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

    public void UpdateWeatherModifier(int change)
    {
        _weatherModifier += change;
    }
}
