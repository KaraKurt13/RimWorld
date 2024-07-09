using Assets.Scripts.Main.SaveData;
using Assets.Scripts.Terrain;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public static class WorldGenerator
{
    public static WorldTileSaveData GenerateWorldTile(int x, int y)
    {
        var tileInfo = World.MapTiles[x, y];
        var worldTile = new WorldTileSaveData();
        InitTerrain(worldTile, tileInfo.BiomeType, tileInfo.TerrainType, Random.Range(0, 1000f));
        return worldTile;
    }

    private static void InitTerrain(WorldTileSaveData worldTile, BiomeTypeEnum biomeType, TerrainTypeEnum terrainType, float seed)
    {
        var width = WorldSettings.MapWidth;
        var height = WorldSettings.MapHeight;
        worldTile.Tiles = new TileSaveData[width, height];
        //var tiles = new TileSaveData[width, height];
        //var _widthOffset = width / 2;
        //var _heightOffset = height / 2;

        var biomeSettings = DataLibrary.Biomes[biomeType];

        var groundMatrix = NoiseHelper.GeneratePerlinNoise(width, height, worldTile.TerrainType, seed);

        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                var tile = new TileSaveData();

                tile.X = i;
                tile.Y = j;

                worldTile.Tiles[i, j] = tile;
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
        GenerateStructures(worldTile);
        GenerateGatherings(worldTile);
        //InitFog();
        //Engine.CreateStructure();
    }

    private static void GenerateLandscape(WorldTileSaveData worldTile, float seed) //standart: scale = 30, octaves = 3, persistence = 0.05, lacunarity = 8f, noisevalue = 0.65f
    {
        var biomeData = DataLibrary.Biomes[worldTile.BiomeType];
        var width = WorldSettings.MapWidth;
        var height = WorldSettings.MapHeight;
        var mineralType = biomeData.BasicMineralType;
        var noiseMatrix = NoiseHelper.GeneratePerlinNoise(width, height, worldTile.TerrainType, seed); // TODO: Generate due to TerrainType of MapTileInfo
        var minValue = DataLibrary.TerrainTypeSettings[worldTile.TerrainType].MinWallSetValue;
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (noiseMatrix[x, y] > minValue)
                {
                    var wall = new WallSaveData();
                    var tile = worldTile.GetTile(x, y);
                    wall.InitTile = tile;
                    wall.Tiles = new()
                    {
                        tile
                    };
                    tile.Object = wall;
                    wall.Type = mineralType;
                    worldTile.Objects.Add(wall);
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
            var gatheringObject = DataLibrary.ObjectTypes[type];

            for (int i = 0; i < amount; i++)
            {
                var tilesToPlaceObject = clusterTiles.Where(t => worldTile.CanPlaceObject(t, gatheringObject.Width, gatheringObject.Height)).ToList();
                var tilesAmount = tilesToPlaceObject.Count();

                if (tilesAmount == 0) continue;

                var randomTile = tilesToPlaceObject[Random.Range(0, tilesAmount)];

                PlaceGatheringObject(gatheringObject.Width, gatheringObject.Height, type, randomTile, worldTile);
            }
        }
        return clusterTiles.ToList();
    }

    private static void PlaceGatheringObject(int width, int height, ThingTypeEnum type, TileSaveData center, WorldTileSaveData worldTile)
    {
        var tiles = new List<TileSaveData>();

        var x = center.X;
        var y = center.Y;
        var gathering = new GatheringObjectSaveData();
        gathering.Type = type;
        gathering.InitTile = worldTile.GetTile(x, y);
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                var tile = worldTile.GetTile(x + i, y + j);
                if (tile.Object != null)
                {
                    Debug.Log("ERROR. gatherings cannot be placed!");
                }
                tile.Object = gathering;
                tiles.Add(tile);
            }
        }
        gathering.Tiles = tiles;
        worldTile.Objects.Add(gathering);

    }

    private static void GenerateStructures(WorldTileSaveData worldTile)
    {
        var structure = new StructureSaveData();
        var prefab = DataLibrary.StructurePrefabs[0]; //Get random prefab
        // Setting walls
        var wallTilemap = prefab.Walls;
        wallTilemap.cellBounds.position.Set(0, 0, 0);
        var tileCenter = worldTile.GetTile(125, 125);
        var clearRadius = wallTilemap.cellBounds.yMax >= wallTilemap.cellBounds.xMax ? wallTilemap.cellBounds.yMax : wallTilemap.cellBounds.xMax;
        foreach (var tile in worldTile.GetTilesCircle(tileCenter, clearRadius))
        {
            if (tile == null || tile.Object == null) continue;
            ClearTile(tile, worldTile);
        }
        foreach (var bound in wallTilemap.cellBounds.allPositionsWithin)
        {
            if (wallTilemap.HasTile(bound))
            {
                var tile = worldTile.GetTile(tileCenter.X + bound.x, tileCenter.Y + bound.y);
                var tileBase = wallTilemap.GetTile(bound);
                var wallEnum = (ThingTypeEnum)Enum.Parse(typeof(ThingTypeEnum), tileBase.name);
                var wall = new WallSaveData();
                wall.Type = wallEnum;
                wall.InitTile = tile;
                tile.Object = wall;
                
                worldTile.Objects.Add(wall);
                structure.Tiles.Add(tile); // ??
            }
        }

        var floorTilemap = prefab.Floor;
        floorTilemap.cellBounds.position.Set(0, 0, 0);
        foreach (var bound in floorTilemap.cellBounds.allPositionsWithin)
        {
            if (floorTilemap.HasTile(bound))
            {
                var tile = worldTile.GetTile(tileCenter.X + bound.x, tileCenter.Y + bound.y);
                var tileBase = floorTilemap.GetTile(bound);
                var floorEnum = (FloorTypeEnum)Enum.Parse(typeof(FloorTypeEnum), tileBase.name);
                tile.FloorType = floorEnum;
            }
        }

        var objectsTilemap = prefab.Objects;
        objectsTilemap.cellBounds.position.Set(0, 0, 0);
        foreach (var bound in objectsTilemap.cellBounds.allPositionsWithin)
        {
            if (objectsTilemap.HasTile(bound))
            {
                var tile = worldTile.GetTile(tileCenter.X + bound.x, tileCenter.Y + bound.y);

                var objFullName = objectsTilemap.GetTile(bound).name;
                var parts = objFullName.Split("_");
                var objectType = (ThingTypeEnum)Enum.Parse(typeof(ThingTypeEnum), parts[0]);
                var objectOrientation = parts.Count() >= 2 ?  // Temp, remove after adding multiple orientations to all objects
                    (ThingOrientation)Enum.Parse(typeof(ThingOrientation), parts[1]) : ThingOrientation.E;

                var objectData = DataLibrary.ObjectTypes[objectType];
                var obj = new BuildingSaveData();
                obj.Type = objectType;
                obj.InitTile = tile;
                obj.Orientation = objectOrientation;
                var tiles = new List<TileSaveData>();

                for (int i = 0; i < objectData.Width; i++)
                {
                    for (int j = 0; j < objectData.Height; j++)
                    {
                        TileSaveData t = null;
                        switch (objectOrientation)
                        {
                            case ThingOrientation.E:
                                t = worldTile.GetTile(obj.InitTile.X + j, obj.InitTile.Y - i);
                                break;
                            case ThingOrientation.N:
                                t = worldTile.GetTile(obj.InitTile.X + i, obj.InitTile.Y + j);
                                break;
                            case ThingOrientation.W:
                                t = worldTile.GetTile(obj.InitTile.X - j, obj.InitTile.Y + i);
                                break;
                            case ThingOrientation.S:
                                t = worldTile.GetTile(obj.InitTile.X - i, obj.InitTile.Y - j);
                                break;
                        }

                        if (t.Object != null)
                        {
                            Debug.Log("ERROR. gatherings cannot be placed!");
                        }
                        tile.Object = obj;
                        tiles.Add(tile);
                    }
                }
                worldTile.Objects.Add(obj);
                obj.Tiles = tiles;
            }
        }

        //structure.Name = prefab.Name;
        //structure.Type = prefab.Type;
        //CurrentWorld.Structures.Add(structure);*/
    }

    private static void ClearTile(TileSaveData tile, WorldTileSaveData worldData)
    {
        var obj = tile.Object;
        var tiles = obj.Tiles;
        worldData.Objects.Remove(obj);
        
        foreach (var t in tiles)
        {
            t.Object = null;
        }
    }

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
        var gen = NoiseHelper.GeneratePerlinNoise(width, height, TerrainTypeEnum.Plain, Random.Range(0, 1000f)); //change to another noise generator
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
        var gen = NoiseHelper.GeneratePerlinNoise(width, height, TerrainTypeEnum.Plain, Random.Range(0, 1000f));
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
