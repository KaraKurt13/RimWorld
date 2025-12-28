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
    private static WorldTileGenerationData _currentWorld;

    public static List<TileGenerationData> _tiles = new();
    public static List<TileGenerationData> _shuffledTiles = new();

    public static WorldTileGenerationData GenerateWorldTile(int x, int y)
    {
        var tileInfo = World.MapTiles[x, y];
        _currentWorld = new WorldTileGenerationData();
        _currentWorld.TerrainType = tileInfo.TerrainType;
        _currentWorld.BiomeType = tileInfo.BiomeType;
        InitTerrain(Random.Range(0, 1000f));
        _currentWorld.MinTemperature = tileInfo.MinTemperature;
        _currentWorld.MaxTemperature = tileInfo.MaxTemperature;
        return _currentWorld;
    }

    private static void InitTerrain(float seed)
    {
        var width = WorldSettings.MapWidth;
        var height = WorldSettings.MapHeight;
        _currentWorld.Tiles = new TileGenerationData[width, height];
        var biomeSettings = DataLibrary.Biomes[_currentWorld.BiomeType];

        var groundMatrix = NoiseHelper.GeneratePerlinNoise(width, height, _currentWorld.TerrainType, seed);

        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                var tile = new TileGenerationData();

                tile.X = i;
                tile.Y = j;

                _currentWorld.Tiles[i, j] = tile;
                _tiles.Add(tile);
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
        _shuffledTiles = _tiles.Shuffle().ToList();
        GenerateLandscape(seed);
        var playerBase = GenerateStructure(StructureTypeEnum.MainStation);
        _currentWorld.PlayerSpawnPoint = new Vector2Int(playerBase.Center.X, playerBase.Center.Y);
        _currentWorld.StructuresData.Add(playerBase);
        _currentWorld.StructuresData.Add(GenerateStructure(StructureTypeEnum.SmallResearchStation));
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
        var generatedBasicMinerals = new List<WallGenerationData>();
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (noiseMatrix[x, y] > minValue)
                {
                    var wall = new WallGenerationData();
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

    private static void GenerateMineralDeposit(TileGenerationData tile, BuildingTypeEnum basicType, BuildingTypeEnum type, int depositAmount)
    {
        var tileForMineral = tile;
        for (int i = 0; i < depositAmount; i++)
        {
            var saveData = tileForMineral.Object as WallGenerationData;
            saveData.Type = type;
            tileForMineral.Object = saveData;

            var neigbours = GetOrthogonalNeighbours(tileForMineral)
                .Where(t => t.Object != null && t.Object is WallGenerationData data && data.Type == basicType);
            if (neigbours.Count() == 0)
            {
                Debug.Log("Not enough tiles for ore generation");
                return;
            }
            tileForMineral = neigbours.ElementAt(Random.Range(0, neigbours.Count()));
        }
    }

    private static IEnumerable<TileGenerationData> GetNeigbourTiles(TileGenerationData tile)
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

    private static IEnumerable<TileGenerationData> GetOrthogonalNeighbours(TileGenerationData tile)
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

    private static void ClearTile(TileGenerationData tile)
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

                // Setting temperature
                var biomeData = DataLibrary.Biomes[tileInfo.BiomeType];
                var temperatureOffset = Random.Range(-8, 8);
                tileInfo.MinTemperature = biomeData.MinTemperature + temperatureOffset;
                tileInfo.MaxTemperature = biomeData.MaxTemperature + temperatureOffset;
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

    private static int _centerX, _centerY;

    private static StructureGenerationData _structureData;

    private static StructureGenerationData GenerateStructure(StructureTypeEnum type)
    {
        _structureData = new StructureGenerationData();
        _structureData.Type = type;
        var tilemapPrefab = DataLibrary.StructurePrefabs[type].GetComponent<StructureTilemap>();
        var structureBounds = tilemapPrefab.GetCombinedBounds();
        _structureData.Center = GetStructureCenter(structureBounds);

        if (_structureData.Center == null)
        {
            throw new Exception($"Can't place structure {type}");
        }

        foreach (var tilemap in tilemapPrefab.GetAllTilemaps())
        {
            var bounds = tilemap.cellBounds;
            var min = new Vector3Int(bounds.xMin - 1, bounds.yMin - 1);
            var max = new Vector3Int(bounds.xMax + 1, bounds.yMax + 1);
            bounds.min = min;
            bounds.max = max;
            for (int x = bounds.xMin; x < bounds.xMax; x++)
            {
                for (int y = bounds.yMin; y < bounds.yMax; y++)
                {
                    var tile = _currentWorld.GetTile(_centerX + x, _centerY + y);
                    if (tile == null) continue;
                    ClearTile(tile);
                    tile.IsReservedForStructure = true;
                }
            }
        }

        foreach (var bound in structureBounds.allPositionsWithin)
        {
            var tile = _currentWorld.GetTile(_centerX + bound.x, _centerY + bound.y);
            if (tilemapPrefab.Walls.HasTile(bound)) PlaceStructureWall(tile, tilemapPrefab.Walls.GetTile(bound));
            if (tilemapPrefab.Floor.HasTile(bound)) PlaceStructureFloor(tile, tilemapPrefab.Floor.GetTile(bound));
            if (tilemapPrefab.Objects.HasTile(bound)) PlaceStructureObject(tile, tilemapPrefab.Objects.GetTile(bound));
            if (tilemapPrefab.Wires.HasTile(bound)) _currentWorld.WireObjects.Add(tile);
            if (tilemapPrefab.Roof.HasTile(bound)) PlaceStructureRoof(tile, tilemapPrefab.Roof.GetTile(bound));
        }
        
        return _structureData;
    }

    private static TileGenerationData GetStructureCenter(BoundsInt structureBounds)
    {
        var possibleCenter = _shuffledTiles.First(t => CanPlaceStructure(t, structureBounds));
        if (possibleCenter == null) return null;

        return possibleCenter;
    }

    private static bool CanPlaceStructure(TileGenerationData tile, BoundsInt bounds)
    {
        _centerX = tile.X - (int)bounds.center.x + 1;
        _centerY = tile.Y - (int)bounds.center.y + 1;

        foreach (var bound in bounds.allPositionsWithin)
        {
            var checkTile = _currentWorld.GetTile(_centerX + bound.x, _centerY + bound.y);
            if (checkTile == null || checkTile.IsReservedForStructure) return false;
        }
        return true;
    }

    private static void PlaceStructureWall(TileGenerationData tile, TileBase tileBase)
    {
        var wall = new WallGenerationData();
        wall.Type = (BuildingTypeEnum)Enum.Parse(typeof(BuildingTypeEnum), tileBase.name);
        wall.InitTile = tile;
        tile.Object = wall;
        _currentWorld.Objects.Add(wall);
    }

    private static void PlaceStructureFloor(TileGenerationData tile, TileBase tileBase)
    {
        tile.FloorType = (FloorTypeEnum)Enum.Parse(typeof(FloorTypeEnum), tileBase.name);
    }

    private static void PlaceStructureRoof(TileGenerationData tile, TileBase tileBase)
    {
        tile.RoofType = RoofTypeEnum.Metal;
    }

    private static void PlaceStructureObject(TileGenerationData tile, TileBase tileBase)
    {
        var objFullName = tileBase.name;
        var parts = objFullName.Split("_");
        var objectType = (BuildingTypeEnum)Enum.Parse(typeof(BuildingTypeEnum), parts[0]);
        var objectOrientation = parts.Count() >= 2 ?  // Temp, remove after adding multiple orientations to all objects
            (ThingOrientation)Enum.Parse(typeof(ThingOrientation), parts[1]) : ThingOrientation.E;

        var objectData = DataLibrary.BuildingTypes[objectType];
        var obj = new BuildingGenerationData();
        obj.Type = objectType;
        obj.InitTile = tile;
        obj.Orientation = objectOrientation;
        var tiles = new List<TileGenerationData>();

        for (int i = 0; i < objectData.Width; i++)
        {
            for (int j = 0; j < objectData.Height; j++)
            {
                TileGenerationData t = null;
                switch (objectOrientation)
                {
                    case ThingOrientation.E:
                        t = _currentWorld.GetTile(obj.InitTile.X + i, obj.InitTile.Y + j);
                        break;
                    case ThingOrientation.N:
                        t = _currentWorld.GetTile(obj.InitTile.X - j, obj.InitTile.Y + i);
                        break;
                    case ThingOrientation.W:
                        t = _currentWorld.GetTile(obj.InitTile.X - i, obj.InitTile.Y - j);
                        break;
                    case ThingOrientation.S:
                        t = _currentWorld.GetTile(obj.InitTile.X + j, obj.InitTile.Y - i);
                        break;
                }

                if (t.Object != null)
                {
                    Debug.Log($"ERROR. {objFullName} cannot be placed because of {t.Object}!");
                }
                tile.Object = obj;
                tiles.Add(tile);
            }
        }
        _currentWorld.Objects.Add(obj);
        _structureData.Buildings.Add(obj);
        obj.Tiles = tiles;
    }
    #endregion Structures

    #region Gatherings
    private static void GenerateGatherings()
    {
        var biome = DataLibrary.Biomes[BiomeTypeEnum.RedWasteland];
        var clustersSetups = biome.GatheringClustersGroupSetups;
        var tiles = _tiles.Where(it => it.Object == null).ToList();
        foreach (var clusterSetup in clustersSetups)
        {
            var clustersAmount = Random.Range(clusterSetup.ClustersMinAmount, clusterSetup.ClustersMaxAmount);

            GenerateGatheringClusterGroup(clusterSetup, clustersAmount, tiles);
        }
    }

    private static void GenerateGatheringClusterGroup(GatheringClustersGroupSetup setup, int clustersAmount, List<TileGenerationData> tiles)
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

    private static List<TileGenerationData> GenerateGatheringCluster(GatheringClusterSetup setup, List<TileGenerationData> tiles, TileGenerationData centerTile)
    {
        var generationType = setup.GenerationType; // Later add different generation depending on type
        var clusterTiles = _currentWorld.GetTilesCircle(centerTile, 6).Where(t => t != null && t.Object == null);

        foreach (var gathering in setup.GetGatherings())
        {
            var type = gathering.Key;
            var amount = gathering.Value;
            var gatheringObject = DataLibrary.BuildingTypes[type];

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

    private static void PlaceGatheringObject(int width, int height, BuildingTypeEnum type, TileGenerationData center)
    {
        var tiles = new List<TileGenerationData>();

        var x = center.X;
        var y = center.Y;
        var gathering = new GatheringObjectGenerationData();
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
    #endregion Gatherings

}
