using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Linq;

public class TileSprites : MonoBehaviour
{
    public TileBase Fog;

    public List<TileBase> GroundTiles;

    public TileBase GetRandom()
    {
        return GroundTiles[Random.Range(0, GroundTiles.Count)];
    }
}
