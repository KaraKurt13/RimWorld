using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MineralGenerationData
{
    public ThingTypeEnum MineralType;

    public float MineralRatio;

    public int AverageTilesAmount;

    public int CalculateMineralDeposits(int stoneTilesCount)
    {
        Debug.Log(MineralRatio);
        Debug.Log(stoneTilesCount * MineralRatio);
        return Mathf.FloorToInt(stoneTilesCount * MineralRatio);
    }
}
