using Assets.Scripts.Terrain;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class WorldGenerator
{
    public static void GenerateWorld()
    {
        MapTileInfo[,] mapTiles = new MapTileInfo[WorldSettings.WorldWidth,WorldSettings.WorldHeigh];
        GenerateBiomes(mapTiles);
        GenerateTerrain(mapTiles);
        World.MapTiles = mapTiles;
        World.Width = WorldSettings.WorldWidth;
        World.Height = WorldSettings.WorldHeigh;
    }

    public static WorldTile GenerateWorldTile(int x, int y)
    {
        var tileInfo = World.MapTiles[x,y];
        return null;
    }

    static void GenerateBiomes(MapTileInfo[,] map)
    {
        var width = WorldSettings.WorldWidth;
        var height = WorldSettings.WorldHeigh;
        var gen = NoiseHelper.GeneratePerlinNoise(width, height, 15f, 5, Random.Range(0, 1000f)); //change to another noise generator
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                var tileInfo = map[i, j] = new MapTileInfo();
                tileInfo.X = i;
                tileInfo.Y = j;
                var value = gen[i, j];
                if (value >= 0 && value <= 0.33)
                {
                    tileInfo.BiomeType = BiomeTypeEnum.RedWasteland;
                }
                else
                {
                    if (value >= 0.34 && value <= 0.67)
                    {
                        tileInfo.BiomeType = BiomeTypeEnum.IcyWasteland;
                    }
                    else
                    {
                        tileInfo.BiomeType = BiomeTypeEnum.RockyWasteland;
                    }
                }
            }
        }

    }

    static void GenerateTerrain(MapTileInfo[,] map)
    {
        var width = WorldSettings.WorldWidth;
        var height = WorldSettings.WorldHeigh;
        var gen = NoiseHelper.GeneratePerlinNoise(width, height, 10f, 10, Random.Range(0, 1000f));
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                var value = gen[i, j];
                if (value >= 0 && value <= 0.33)
                {
                    map[i, j].TerrainType = TerrainTypeEnum.Plain;
                }
                else
                {
                    if (value >= 0.34 && value <= 0.67)
                    {
                        map[i, j].TerrainType = TerrainTypeEnum.Hills;
                    }
                    else
                    {
                        map[i, j].TerrainType = TerrainTypeEnum.Mountains;
                    }
                }
            }
        }
    }
}
