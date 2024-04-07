using Assets.Scripts.Main.SaveData;
using Assets.Scripts.Terrain;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class WorldGenerator
{
    #region WorldTileGeneration
    public static WorldTileSaveData GenerateWorldTile(int x, int y)
    {
        DataLibrary.Init();
        var tileInfo = World.MapTiles[x, y];
        var worldTile = new WorldTileSaveData();
        InitTerrain(worldTile, tileInfo.BiomeType, tileInfo.TerrainType, Random.Range(0, 1000f));
        return null;
    }

    private static void InitTerrain(WorldTileSaveData worldTile, BiomeTypeEnum biomeType, TerrainTypeEnum terrainType, float seed)
    {
        var width = WorldSettings.MapWidth;
        var height = WorldSettings.MapHeight;
        var tiles = new TileSaveData[width, height];
        //var _widthOffset = width / 2;
        //var _heightOffset = height / 2;

        var biomeSettings = DataLibrary.Biomes[biomeType];

        var groundMatrix = NoiseHelper.GeneratePerlinNoise(width, height, 30f, 3, seed);

        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                var tile = new TileSaveData();

                tile.X = i;
                tile.Y = j;

                tiles[i, j] = tile;
                if (groundMatrix[i, j] < 0.5)
                {
                    tile.GroundType = biomeSettings.PrimaryGround;
                }
                else
                {
                    tile.GroundType = biomeSettings.SecondaryGround;
                }

            }
        }

        GenerateLandscape(worldTile, seed);
        GenerateGatherings(worldTile);
        //InitFog();
        //Engine.CreateStructure();
    }

    private static void GenerateLandscape(WorldTileSaveData worldTile, float seed) //standart: scale = 30, octaves = 3, persistence = 0.05, lacunarity = 8f, noisevalue = 0.65f
    {
        var width = WorldSettings.MapWidth;
        var height = WorldSettings.MapHeight;
        var noiseMatrix = NoiseHelper.GeneratePerlinNoise(width, height, 30f, 3, seed); // TODO: Generate due to TerrainType of MapTileInfo
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (noiseMatrix[x, y] > 0.65f)
                {
                    worldTile.Tiles[x, y].Object = new WallSaveData();
                    var wall = (WallSaveData)worldTile.Tiles[x, y].Object;
                    wall.Type = BuildingTypeEnum.RockWall;
                    //Engine.CreateWall(GetTile(x - _widthOffset, y - _heightOffset), BuildingTypeEnum.RockWall, Engine.Resources.BiomeResources.BasicStone);
                }
            }
        }
    }

    private static void GenerateGatherings(WorldTileSaveData worldTile)
    {
        var biome = DataLibrary.Biomes[BiomeTypeEnum.RedWasteland];
        var clustersSetups = biome.GatheringClustersGroupSetups;
        var tiles = worldTile.GetAllTiles().Where(it => it.Object == null).ToList();
        foreach (var clusterSetup in clustersSetups)
        {
            var clustersAmount = Random.Range(clusterSetup.ClustersMinAmount, clusterSetup.ClustersMaxAmount);

            GenerateGatheringClusterGroup(clusterSetup, clustersAmount, worldTile, tiles);
        }
        Debug.Log("Gatherings generated");
    }

    private static void GenerateGatheringClusterGroup(GatheringClustersGroupSetup setup, int clustersAmount, WorldTileSaveData worldTile, List<TileSaveData> tiles)
    {
        var possibleCenterTiles = tiles.Where(t => worldTile.GetTilesCircle(t, 6).Count() > 40).ToList(); // Add some kind of calculation of required tiles

        for (int i = 0; i <= clustersAmount; i++)
        {
            var clusterCenter = possibleCenterTiles[Random.Range(0, possibleCenterTiles.Count())];
            possibleCenterTiles.Remove(clusterCenter);
            var clusterTiles = GenerateGatheringCluster(setup.ClusterSetup, worldTile, tiles, clusterCenter);

            possibleCenterTiles.RemoveAll(t => clusterTiles.Contains(t));
            if (possibleCenterTiles.Count == 0) break;
            Debug.Log("Cluster group generated");
        }
    }

    private static List<TileSaveData> GenerateGatheringCluster(GatheringClusterSetup setup, WorldTileSaveData worldTile, List<TileSaveData> tiles, TileSaveData centerTile)
    {
        var generationType = setup.GenerationType; // Later add different generation depending on type
        var clusterTiles = worldTile.GetTilesCircle(centerTile, 6).Where(t => t != null && t.Object == null);

        foreach (var gathering in setup.GetGatherings())
        {
            var type = gathering.Key;
            var amount = gathering.Value;
            var gatheringObject = DataLibrary.GatheringTypes[type];

            for (int i = 0; i < amount; i++)
            {
                var tilesToPlaceObject = clusterTiles.Where(t => worldTile.CanPlaceObject(t, gatheringObject.Width, gatheringObject.Height)).ToList();
                var tilesAmount = tilesToPlaceObject.Count();

                if (tilesAmount == 0) continue;

                var randomTile = tilesToPlaceObject[Random.Range(0, tilesAmount)];

                randomTile.Object = new GatheringObjectSaveData();
                var gath = (GatheringObjectSaveData)randomTile.Object;
                gath.Type = type;
                //Engine.CreateGatheringObject(type, randomTile);
            }
        }
        Debug.Log("Cluster generated");
        return clusterTiles.ToList();
    }

    #endregion WorldTileGeneration
    #region WorldGeneration
    public static void GenerateWorld()
    {
        MapTileInfo[,] mapTiles = new MapTileInfo[WorldSettings.WorldWidth,WorldSettings.WorldHeigh];
        GenerateBiomes(mapTiles);
        GenerateTerrain(mapTiles);
        World.MapTiles = mapTiles;
        World.Width = WorldSettings.WorldWidth;
        World.Height = WorldSettings.WorldHeigh;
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
#endregion WorldGeneration
}
