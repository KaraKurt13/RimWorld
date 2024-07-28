using Assets.Scripts.Helpers;
using Assets.Scripts.Main.SaveData;
using Assets.Scripts.Objects;
using Assets.Scripts.Terrain;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using Debug = UnityEngine.Debug;
using Random = UnityEngine.Random;

public static class WorldGenerator
{
    private static WorldTileSaveData _currentWorld;

    public static WorldTileSaveData GenerateWorldTile(int x, int y)
    {
        var tileInfo = World.MapTiles[x, y];
        _currentWorld = new WorldTileSaveData();
        InitTerrain(tileInfo.BiomeType, tileInfo.TerrainType, Random.Range(0, 1000f));
        return _currentWorld;
    }

    private static void InitTerrain(BiomeTypeEnum biomeType, TerrainTypeEnum terrainType, float seed)
    {
        var width = WorldSettings.MapWidth;
        var height = WorldSettings.MapHeight;
        _currentWorld.Tiles = new TileSaveData[width, height];
        var biomeSettings = DataLibrary.Biomes[biomeType];

        var groundMatrix = NoiseHelper.GeneratePerlinNoise(width, height, _currentWorld.TerrainType, seed);

        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                var tile = new TileSaveData();

                tile.X = i;
                tile.Y = j;

                _currentWorld.Tiles[i, j] = tile;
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

        GenerateLandscape(seed);
        GenerateStructure(StructureTypeEnum.MainStation);
        //GenerateGatherings();
    }

    private static void GenerateLandscape(float seed) //standart: scale = 30, octaves = 3, persistence = 0.05, lacunarity = 8f, noisevalue = 0.65f
    {
        var biomeData = DataLibrary.Biomes[_currentWorld.BiomeType];
        var width = WorldSettings.MapWidth;
        var height = WorldSettings.MapHeight;
        var basicMineralType = biomeData.BasicMineralType;
        var noiseMatrix = NoiseHelper.GeneratePerlinNoise(width, height, _currentWorld.TerrainType, seed); // TODO: Generate due to TerrainType of MapTileInfo
        var minValue = DataLibrary.TerrainTypeSettings[_currentWorld.TerrainType].MinWallSetValue;
        var generatedBasicMinerals = new List<WallSaveData>();
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (noiseMatrix[x, y] > minValue)
                {
                    var wall = new WallSaveData();
                    var tile = _currentWorld.GetTile(x, y);
                    wall.InitTile = tile;
                    wall.Tiles = new()
                    {
                        tile
                    };
                    tile.Object = wall;
                    wall.Type = basicMineralType;
                    _currentWorld.Objects.Add(wall);
                    generatedBasicMinerals.Add(wall);
                }
            }
        }

        var totalBasicMineralCount = generatedBasicMinerals.Count;
        foreach (var mineral in biomeData.MineralsGenerationData)
        {
            var mineralAmount = mineral.CalculateMineralDeposits(totalBasicMineralCount);
            for (int i = 0; i < mineralAmount; i++)
            {
                var availableTiles = generatedBasicMinerals.Where(t => t.Type == basicMineralType);
                var stone = generatedBasicMinerals.Where(t => t.Type == basicMineralType).ElementAt(Random.Range(0, availableTiles.Count()));
                GenerateMineralDeposit(stone.InitTile, basicMineralType, mineral.MineralType, mineral.AverageTilesAmount); // add calculation of amount?
            }
        }
    }

    private static void GenerateMineralDeposit(TileSaveData tile, ThingTypeEnum basicType, ThingTypeEnum type, int depositAmount)
    {
        var tileForMineral = tile;
        for (int i = 0; i < depositAmount; i++)
        {
            var saveData = tileForMineral.Object as WallSaveData;
            saveData.Type = type;
            tileForMineral.Object = saveData;

            var neigbours = GetOrthogonalNeighbours(tileForMineral)
                .Where(t => t.Object != null && t.Object is WallSaveData data && data.Type == basicType);
            if (neigbours.Count() == 0)
            {
                Debug.Log("Not enough tiles for ore generation");
                return;
            }
            tileForMineral = neigbours.ElementAt(Random.Range(0, neigbours.Count()));
        }
    }

    private static IEnumerable<TileSaveData> GetNeigbourTiles(TileSaveData tile)
    {
        int[] rowOffsets = { -1, 1, 0, 0, -1, -1, 1, 1 };
        int[] colOffsets = { 0, 0, -1, 1, -1, 1, -1, 1 };
        for (int i = 0; i < rowOffsets.Length; i++)
        {
            int newRow = tile.X + rowOffsets[i];
            int newCol = tile.Y + colOffsets[i];
            var neighbour = _currentWorld.GetTile(newRow, newCol);
            if (neighbour != null)
            {
                yield return neighbour;
            }
        }
    }

    private static IEnumerable<TileSaveData> GetOrthogonalNeighbours(TileSaveData tile)
    {
        int[] rowOffsetsOrt = { -1, 1, 0, 0 };
        int[] colOffsetsOrt = { 0, 0, -1, 1 };
        for (int i = 0; i < rowOffsetsOrt.Length; i++)
        {
            int newRow = tile.X + rowOffsetsOrt[i];
            int newCol = tile.Y + colOffsetsOrt[i];
            var neighbour = _currentWorld.GetTile(newRow, newCol);
            if (neighbour != null)
            {
                yield return neighbour;
            }
        }
    }

    private static void GenerateGatherings()
    {
        var biome = DataLibrary.Biomes[BiomeTypeEnum.RedWasteland];
        var clustersSetups = biome.GatheringClustersGroupSetups;
        var tiles = _currentWorld.GetAllTiles().Where(it => it.Object == null).ToList();
        foreach (var clusterSetup in clustersSetups)
        {
            var clustersAmount = Random.Range(clusterSetup.ClustersMinAmount, clusterSetup.ClustersMaxAmount);

            GenerateGatheringClusterGroup(clusterSetup, clustersAmount, tiles);
        }
    }

    private static void GenerateGatheringClusterGroup(GatheringClustersGroupSetup setup, int clustersAmount, List<TileSaveData> tiles)
    {
        var possibleCenterTiles = tiles.Where(t => _currentWorld.GetTilesCircle(t, 6).Count() > 40).ToList(); // Add some kind of calculation of required tiles

        for (int i = 0; i <= clustersAmount; i++)
        {
            var clusterCenter = possibleCenterTiles[Random.Range(0, possibleCenterTiles.Count())];
            possibleCenterTiles.Remove(clusterCenter);
            var clusterTiles = GenerateGatheringCluster(setup.ClusterSetup, tiles, clusterCenter);

            possibleCenterTiles.RemoveAll(t => clusterTiles.Contains(t));
            if (possibleCenterTiles.Count == 0) break;
        }
    }

    private static List<TileSaveData> GenerateGatheringCluster(GatheringClusterSetup setup, List<TileSaveData> tiles, TileSaveData centerTile)
    {
        var generationType = setup.GenerationType; // Later add different generation depending on type
        var clusterTiles = _currentWorld.GetTilesCircle(centerTile, 6).Where(t => t != null && t.Object == null);

        foreach (var gathering in setup.GetGatherings())
        {
            var type = gathering.Key;
            var amount = gathering.Value;
            var gatheringObject = DataLibrary.ThingTypes[type];

            for (int i = 0; i < amount; i++)
            {
                var tilesToPlaceObject = clusterTiles.Where(t => _currentWorld.CanPlaceObject(t, gatheringObject.Width, gatheringObject.Height)).ToList();
                var tilesAmount = tilesToPlaceObject.Count();

                if (tilesAmount == 0) continue;

                var randomTile = tilesToPlaceObject[Random.Range(0, tilesAmount)];

                PlaceGatheringObject(gatheringObject.Width, gatheringObject.Height, type, randomTile);
            }
        }
        return clusterTiles.ToList();
    }

    private static void PlaceGatheringObject(int width, int height, ThingTypeEnum type, TileSaveData center)
    {
        var tiles = new List<TileSaveData>();

        var x = center.X;
        var y = center.Y;
        var gathering = new GatheringObjectSaveData();
        gathering.Type = type;
        gathering.InitTile = _currentWorld.GetTile(x, y);
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                var tile = _currentWorld.GetTile(x + i, y + j);
                if (tile.Object != null)
                {
                    Debug.Log("ERROR. gatherings cannot be placed!");
                }
                tile.Object = gathering;
                tiles.Add(tile);
            }
        }
        gathering.Tiles = tiles;
        _currentWorld.Objects.Add(gathering);

    }

    private static void ClearTile(TileSaveData tile)
    {
        var obj = tile.Object;
        if (obj == null) return;
        var tiles = obj.Tiles;
        _currentWorld.Objects.Remove(obj);
        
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

    #region Structures
    private static void GenerateStructure(StructureTypeEnum type)
    {
        var structure = new StructureSaveData();
        var tilemapPrefab = DataLibrary.StructurePrefabs[type].GetComponent<StructureTilemap>();
        var structureCenter = GetStructureCenter(tilemapPrefab.GetCombinedBounds());
        if (structureCenter == null)
        {
            Debug.Log("CANT PLACE STRUCTURE!");
            return;
        }

        foreach (var tilemap in tilemapPrefab.GetAllTilemaps())
        {
            tilemap.cellBounds.center.Set(structureCenter.X, structureCenter.Y, 0);
            var bounds = tilemap.cellBounds;
            var min = new Vector3Int(bounds.xMin - 1, bounds.yMin - 1);
            var max = new Vector3Int(bounds.xMax + 1, bounds.yMax + 1);
            bounds.min = min;
            bounds.max = max;
            for (int x = bounds.xMin; x <= bounds.xMax; x++)
            {
                for (int y = bounds.yMin; y <= bounds.yMax; y++)
                {
                    var tile = _currentWorld.GetTile(structureCenter.X + x, structureCenter.Y + y);
                    if (tile != null) ClearTile(tile);
                }
            }
        }

        PlaceStructureFloor(tilemapPrefab.Floor, structureCenter);
        PlaceStructureWalls(tilemapPrefab.Walls, structureCenter);
        //PlaceStructureObjects(tilemapPrefab.Objects, structureCenter);
        return;
    }

    private static TileSaveData GetStructureCenter(BoundsInt structureBounds)
    {
        Stopwatch stop = new Stopwatch();
        stop.Start();
        var possibleCenter = _currentWorld.GetAllTiles().ToList().Shuffle().First(t => CanPlaceStructure(t, structureBounds));

        if (possibleCenter == null) return null;
        Debug.Log(stop.ElapsedMilliseconds);
        stop.Stop();
        return possibleCenter;
    }

    private static bool CanPlaceStructure(TileSaveData tile, BoundsInt bounds)
    {
        Debug.Log(tile.X + " _ " + tile.Y);
        
        var tileX = tile.X;
        var tileY = tile.Y;
        foreach (var bound in bounds.allPositionsWithin)
        {
            var checkTile = _currentWorld.GetTile(bound.x + tileX, bound.y + tileY);
            if (checkTile == null || checkTile.IsReservedForStructure) return false;
        }
        
        
        return true;
    }

    private static void PlaceStructureWalls(Tilemap walls, TileSaveData center)
    {
        foreach (var bound in walls.cellBounds.allPositionsWithin)
        {
            if (walls.HasTile(bound))
            {
                var tile = _currentWorld.GetTile(center.X + bound.x, center.Y + bound.y);
                var tileBase = walls.GetTile(bound);
                var wallEnum = (ThingTypeEnum)Enum.Parse(typeof(ThingTypeEnum), tileBase.name);
                var wall = new WallSaveData();
                wall.Type = wallEnum;
                wall.InitTile = tile;
                tile.Object = wall;

                _currentWorld.Objects.Add(wall);
            }
        }
    }

    private static void PlaceStructureFloor(Tilemap floor, TileSaveData center)
    {
        foreach (var bound in floor.cellBounds.allPositionsWithin)
        {
            if (floor.HasTile(bound))
            {
                var tile = _currentWorld.GetTile(center.X + bound.x,center.Y + bound.y);
                var tileBase = floor.GetTile(bound);
                var floorEnum = (FloorTypeEnum)Enum.Parse(typeof(FloorTypeEnum), tileBase.name);
                tile.FloorType = floorEnum;
            }
        }
    }

    private static void PlaceStructureObjects(Tilemap objects, TileSaveData center)
    {
        foreach (var bound in objects.cellBounds.allPositionsWithin)
        {
            if (objects.HasTile(bound))
            {
                var tile = _currentWorld.GetTile(center.X + bound.x, center.Y + bound.y);

                var objFullName = objects.GetTile(bound).name;
                var parts = objFullName.Split("_");
                var objectType = (ThingTypeEnum)Enum.Parse(typeof(ThingTypeEnum), parts[0]);
                var objectOrientation = parts.Count() >= 2 ?  // Temp, remove after adding multiple orientations to all objects
                    (ThingOrientation)Enum.Parse(typeof(ThingOrientation), parts[1]) : ThingOrientation.E;

                var objectData = DataLibrary.ThingTypes[objectType];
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
                                t = _currentWorld.GetTile(obj.InitTile.X + j, obj.InitTile.Y - i);
                                break;
                            case ThingOrientation.N:
                                t = _currentWorld.GetTile(obj.InitTile.X + i, obj.InitTile.Y + j);
                                break;
                            case ThingOrientation.W:
                                t = _currentWorld.GetTile(obj.InitTile.X - j, obj.InitTile.Y + i);
                                break;
                            case ThingOrientation.S:
                                t = _currentWorld.GetTile(obj.InitTile.X - i, obj.InitTile.Y - j);
                                break;
                        }

                        if (t.Object != null)
                        {
                            Debug.Log($"ERROR. {objFullName} cannot be placed!");
                        }
                        tile.Object = obj;
                        tiles.Add(tile);
                    }
                }
                _currentWorld.Objects.Add(obj);
                obj.Tiles = tiles;
            }
        }
    }

    /*private static void GenerateStructures()
    {
        var structure = new StructureSaveData();
        var prefab = DataLibrary.StructurePrefabs[0]; //Get random prefab
        // Setting walls
        var wallTilemap = prefab.Walls;
        wallTilemap.cellBounds.position.Set(0, 0, 0);
        var tileCenter = _currentWorld.GetTile(125, 125);
        var clearRadius = wallTilemap.cellBounds.yMax >= wallTilemap.cellBounds.xMax ? wallTilemap.cellBounds.yMax : wallTilemap.cellBounds.xMax;
        foreach (var tile in _currentWorld.GetTilesCircle(tileCenter, clearRadius))
        {
            if (tile == null || tile.Object == null) continue;
            ClearTile(tile);
        }
        foreach (var bound in wallTilemap.cellBounds.allPositionsWithin)
        {
            if (wallTilemap.HasTile(bound))
            {
                var tile = _currentWorld.GetTile(tileCenter.X + bound.x, tileCenter.Y + bound.y);
                var tileBase = wallTilemap.GetTile(bound);
                var wallEnum = (ThingTypeEnum)Enum.Parse(typeof(ThingTypeEnum), tileBase.name);
                var wall = new WallSaveData();
                wall.Type = wallEnum;
                wall.InitTile = tile;
                tile.Object = wall;

                _currentWorld.Objects.Add(wall);
                structure.Tiles.Add(tile); // ??
            }
        }

        var floorTilemap = prefab.Floor;
        floorTilemap.cellBounds.position.Set(0, 0, 0);
        foreach (var bound in floorTilemap.cellBounds.allPositionsWithin)
        {
            if (floorTilemap.HasTile(bound))
            {
                var tile = _currentWorld.GetTile(tileCenter.X + bound.x, tileCenter.Y + bound.y);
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
                var tile = _currentWorld.GetTile(tileCenter.X + bound.x, tileCenter.Y + bound.y);

                var objFullName = objectsTilemap.GetTile(bound).name;
                var parts = objFullName.Split("_");
                var objectType = (ThingTypeEnum)Enum.Parse(typeof(ThingTypeEnum), parts[0]);
                var objectOrientation = parts.Count() >= 2 ?  // Temp, remove after adding multiple orientations to all objects
                    (ThingOrientation)Enum.Parse(typeof(ThingOrientation), parts[1]) : ThingOrientation.E;

                var objectData = DataLibrary.ThingTypes[objectType];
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
                                t = _currentWorld.GetTile(obj.InitTile.X + j, obj.InitTile.Y - i);
                                break;
                            case ThingOrientation.N:
                                t = _currentWorld.GetTile(obj.InitTile.X + i, obj.InitTile.Y + j);
                                break;
                            case ThingOrientation.W:
                                t = _currentWorld.GetTile(obj.InitTile.X - j, obj.InitTile.Y + i);
                                break;
                            case ThingOrientation.S:
                                t = _currentWorld.GetTile(obj.InitTile.X - i, obj.InitTile.Y - j);
                                break;
                        }

                        if (t.Object != null)
                        {
                            Debug.Log($"ERROR. {objFullName} cannot be placed!");
                        }
                        tile.Object = obj;
                        tiles.Add(tile);
                    }
                }
                _currentWorld.Objects.Add(obj);
                obj.Tiles = tiles;
            }
        }
    }

    private void */
    #endregion Structures
}
