using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Biome Setup")]
public class BiomeSetup : ScriptableObject
{
    public int CollectablesAmount;

    public int AverageTemperature;

    public List<GatheringObjectTypeEnum> Gatherings; //temp object
}
