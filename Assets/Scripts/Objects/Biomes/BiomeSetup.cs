using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Biome Setup")]
public class BiomeSetup : ScriptableObject
{
    public int GatheringsAmount;

    public int AverageTemperature;

    public List<GatheringObjectTypeEnum> Gatherings; //temp object
}
