using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class BiomeResources : MonoBehaviour
{
    public TileBase BasicStone;

    public Dictionary<BiomeTypeEnum, BiomeSetup> BiomeSetups;
}
