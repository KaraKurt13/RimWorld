using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Linq;
using Assets.Scripts.Terrain;

public class TileSprites
{
    public TileBase Fog;

    public Dictionary<GroundTypeEnum, TileBase> GroundTiles;

    public TileSprites()
    {
        Fog = Resources.Load<TileBase>("TileBases/Fog");

        GroundTiles = new Dictionary<GroundTypeEnum, TileBase>();
        foreach (GroundTypeEnum type in System.Enum.GetValues(typeof(GroundTypeEnum)))
        {
            var tileSprite = Resources.Load<TileBase>("TileBases/Ground/" + type.ToString());
            GroundTiles.Add(type, tileSprite);
        }
    }

    /*public TileBase GetRandom()
    {
        return GroundTiles[Random.Range(0, GroundTiles.Count)];
    }*/

    public TileBase GetGroundTile(GroundTypeEnum type)
    {
        return GroundTiles[type];
    }
}
