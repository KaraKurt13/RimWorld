using Assets.Scripts.Terrain;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapTileInfo
{
    public int X, Y;

    public TerrainTypeEnum TerrainType;

    public BiomeTypeEnum BiomeType;

    public int MinTemperature, MaxTemperature;
}
