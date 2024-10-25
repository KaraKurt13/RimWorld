using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Linq;
using Assets.Scripts.Terrain;
using Assets.Scripts.Main.Weather;

public class TileSprites
{
    public TileBase Fog;

    public Dictionary<GroundTypeEnum, TileBase> GroundTiles;

    public Dictionary<FloorTypeEnum, TileBase> FloorTiles;

    public Dictionary<PrecipitationTypeEnum, TileBase> PrecipitationTiles;

    public TileSprites()
    {
        Fog = Resources.Load<TileBase>("TileBases/Fog");

        GroundTiles = new();
        foreach (GroundTypeEnum type in System.Enum.GetValues(typeof(GroundTypeEnum)))
        {
            var tileSprite = Resources.Load<TileBase>("TileBases/Ground/" + type.ToString());
            GroundTiles.Add(type, tileSprite);
        }

        FloorTiles = new();
        foreach (FloorTypeEnum type in System.Enum.GetValues(typeof(FloorTypeEnum)))
        {
            var tileSprite = Resources.Load<TileBase>("TileBases/Floor/" + type.ToString());
            FloorTiles.Add(type, tileSprite);
        }

        PrecipitationTiles = new();
        foreach (PrecipitationTypeEnum type in System.Enum.GetValues(typeof(PrecipitationTypeEnum)))
        {
            var tileSprite = Resources.Load<TileBase>("TileBases/Precipitation/" + type.ToString());
            PrecipitationTiles.Add(type, tileSprite);
        }

    }
}
