using Assets.Scripts.Helpers;
using Assets.Scripts.Main;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeatherRequirements : RequirementBase
{
    public List<BiomeTypeEnum> PossibleBiomes = new();

    public float MinTemperature = -110;

    public float MaxTemperature = 100;

    public List<TimeOfDay> PossibleTimesOfDay = new();

    public override bool IsFulfilled()
    {
        if (PossibleTimesOfDay.Count != 0)
        {
            if (!PossibleTimesOfDay.Contains(Find.TimeController.CurrentTimeOfDay)) return false;
        }

        if (PossibleBiomes.Count != 0)
        {
            if (!PossibleBiomes.Contains(Find.CurrentWorld.Stats.BiomeType)) return false;
        }

        var temperature = Find.CurrentWorld.Stats.Temperature;
        if (temperature < MinTemperature || temperature > MaxTemperature) return false;

        return true;
    }
}
