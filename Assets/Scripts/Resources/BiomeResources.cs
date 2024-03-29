using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class BiomeResources : MonoBehaviour
{
    public TileBase BasicStone;

    public BiomeSetup BasicBiome; // temp

    //public Dictionary<BiomeTypeEnum, BiomeSetup> BiomeSetups = new Dictionary<BiomeTypeEnum, BiomeSetup>();

    public void Init() // put all info to XML later
    {
        //BiomeSetups.Add(BiomeTypeEnum.BasicBiome, BasicBiome);
    }
}
