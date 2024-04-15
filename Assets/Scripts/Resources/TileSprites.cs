using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Linq;
using Assets.Scripts.Terrain;
using UnityEngine.WSA;

public class TileSprites
{
    public TileBase Fog;

    public Dictionary<GroundTypeEnum, TileBase> GroundTiles;

    public Dictionary<FloorTypeEnum, TileBase> FloorTiles;

    public TileSprites()
    {
        Fog = Resources.Load<TileBase>("TileBases/Fog");

        GroundTiles = new Dictionary<GroundTypeEnum, TileBase>();
        foreach (GroundTypeEnum type in System.Enum.GetValues(typeof(GroundTypeEnum)))
        {
            var tileSprite = Resources.Load<TileBase>("TileBases/Ground/" + type.ToString());
            GroundTiles.Add(type, tileSprite);
        }

        FloorTiles = new Dictionary<FloorTypeEnum, TileBase>();
        foreach (FloorTypeEnum type in System.Enum.GetValues(typeof(FloorTypeEnum)))
        {
            var tileSprite = Resources.Load<TileBase>("TileBases/Floor/" + type.ToString());
            FloorTiles.Add(type, tileSprite);
        }
    }
}
