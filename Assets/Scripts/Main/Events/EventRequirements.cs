using Assets.Scripts.Helpers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventRequirements : RequirementBase
{
    public int AgressivityLevel { get; }

    public BiomeTypeEnum BiomeType { get; }

    public override bool IsFulfilled()
    {
        if (Find.CurrentWorld.Stats.BiomeType != BiomeType) return false;

        return true;
    }
}
