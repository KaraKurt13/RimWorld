using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MineralGenerationData
{
    public BuildingTypeEnum MineralType;

    public float MineralRatio;

    public int AverageTilesAmount;

    public int CalculateMineralDeposits(int stoneTilesCount)
    {
        return Mathf.FloorToInt(stoneTilesCount * MineralRatio);
    }
}
