using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Linq;
using Assets.Scripts.Terrain;
using System;
using Random = UnityEngine.Random;
using Unity.VisualScripting;
using Assets.Scripts.Main.SaveData;
using UnityEngine.Video;
using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Properties;
using Assets.Scripts.Objects.Content;
using Assets.Scripts.Main.Modifiers;
using Assets.Scripts.Helpers;
using Assets.Scripts.Objects.Infrastructure;
using Assets.Scripts.Terrain.Navigation;

public class WorldTile
{
    public Engine Engine;

    private Tile[,] Tiles;

    private Chunk[,] ChunksArray;

    public List<WorldTileModifierBase> Modifiers;

    public WorldTileStats Stats;

    public List<Chunk> Chunks = new();

    public int ChunkXAmount, ChunkYAmount;

    public List<Structure> Structures = new List<Structure>();

    public List<Thing> Things = new List<Thing>();

    public int Width, Height;

    /// <summary>
    /// Returns tile of certain cell coordinates
    /// </summary>
    /// <param name="x">X cell cordinate</param>
    /// <param name="y">Y cell coordinate</param>
    /// <returns></returns>
    public Tile GetTile(int x, int y)
    {
        if (x >= Width || x < 0 || y >= Height || y < 0) return null;
        return Tiles[x, y];
    }

    /// <summary>
    /// Return tile of certain world position
    /// </summary>
    /// <param name="position">World position</param>
    /// <returns></returns>
    public Tile GetTile(Vector2 position)
    {
        var tilePos = Engine.Terrain.WorldToCell(position);
        var x = tilePos.x;
        var y = tilePos.y;
        if (x >= Width || x < 0 || y >= Height || y < 0) return null;
        return Tiles[x, y];
    }

    public IEnumerable<Tile> GetAllTiles()
    {
        for (int i = 0; i < Width; i++)
        {
            for (int j = 0; j < Height; j++)
            {
                yield return Tiles[i, j];
            }
        }
    }

    public IEnumerable<Tile> GetTilesCircle(Tile centerTile, int radius) // CHANGE LATER
    {
        for (int y = -radius; y <= radius; y++)
            for (int x = -radius; x <= radius; x++)
                if (x * x + y * y <= radius * radius)
                {
                    var tile = GetTile(centerTile.X + x, centerTile.Y + y);
                    if (tile != null) yield return tile;
                }
    }

    public IEnumerable<Tile> GetTilesRing(Tile centerTile, int radius)
    {
        var circle = GetTilesCircle(centerTile, radius);
        return circle.Where(t => t.GetOrthogonalNeighbours().Any(n => !circle.Contains(n)));
    }

    public void InitTerrain()
    {
        Width = WorldSettings.MapWidth;
        Height = WorldSettings.MapHeight;
        Tiles = new Tile[Width, Height];
        Stats = new WorldTileStats();

        var worldTileData = GameManager.CurrentWorldTile;
        Stats.BiomeType = worldTileData.BiomeType;
        Stats.MinTemperature = worldTileData.MinTemperature;
        Stats.MaxTemperature = worldTileData.MaxTemperature;
        PlaceGroundTiles(worldTileData);
        Engine.NavigationManager.Initialize(new NavigationGrid(Width, Height, Constants.TileSize));

        InitChunks();
        PlaceObjects(worldTileData);
    }

    public void DestroyWallObject(Tile tile)
    {
        Engine.Terrain.SetWall(tile.X, tile.Y, null);
        Engine.Terrain.UpdateWallsCollider();
    }

    public void DestroyWireObject(Tile tile)
    {
        Engine.Terrain.SetWire(tile.X, tile.Y, null);
    }

    private void PlaceGroundTiles(WorldTileGenerationData data)
    {
        var terrain = Engine.Terrain;
        for (int x = 0; x < Width; x++) 
        {
            for (int y = 0; y < Height; y++) 
            {
                var tile = new Tile(x, y, Engine.Terrain.GetCellCenterWorld(new Vector3Int(x, y)));
                var tileData = data.Tiles[x, y];
                tile.WorldTile = this;
                Tiles[x, y] = tile;
                terrain.SetGround(x, y, DataLibrary.TileSprites.GroundTiles[tileData.GroundType]);
                
                if (tileData.FloorType != FloorTypeEnum.None)
                {
                    var floorType = DataLibrary.TileSprites.FloorTiles[tileData.FloorType];
                    terrain.SetFloor(tile.X, tile.Y, floorType);
                }

                if (tileData.RoofType != RoofTypeEnum.None)
                {
                    tile.RoofType = RoofTypeEnum.Metal;
                    terrain.SetRoof(tile.X, tile.Y, DataLibrary.RoofBase);
                }
            }
        }

        foreach (var tile in Tiles)
        {
            tile.InitNeighbours();
        }
    }

    private void PlaceObjects(WorldTileGenerationData data)
    {
        foreach (var structure in data.StructuresData) GenerateStructureContent(structure);

        foreach (var objData in data.Objects)
        {
            switch (objData.ObjectCategory)
            {
                case ThingCategoryEnum.Building:
                    PlaceBuilding((BuildingGenerationData)objData);
                    break;
                case ThingCategoryEnum.GatheringObject:
                    PlaceGathering((GatheringObjectGenerationData)objData);
                    break;
                case ThingCategoryEnum.Wall:
                    PlaceWall((WallGenerationData)objData);
                    break;
            }
        }

        Engine.Terrain.UpdateWallsCollider();

        foreach (var wireData in data.WireObjects)
        {
            var tile = Tiles[wireData.X, wireData.Y];
            Engine.CreateWire(tile, true);
        }
    }

    private void GenerateStructureContent(StructureGenerationData structure)
    {
        // Creating and filling contentPool with content, specified for this type and category of structure
        var contentPool = new ContentPool();
        FillContentPool(structure.Type, contentPool);

        var thingsWithContent = structure.Buildings
            .Select(b => (BuildingData: b, Category: DataLibrary.GetPropertyCategory(DataLibrary.BuildingTypes[b.Type].PropertyType)))
            .Where(b => b.Category != PropertyCategoryEnum.None)
            .ToList();

        var terminals = thingsWithContent
            .Where(b => b.Category == PropertyCategoryEnum.Terminal);
        var itemContainers = thingsWithContent
            .Where(b => b.Category == PropertyCategoryEnum.ItemsContainer);

        var containersAmount = itemContainers.Count();
        var terminalsAmount = terminals.Count();
        
        contentPool.GuaranteedItemsShareFactor = containersAmount == 0 ?
            0 : Mathf.CeilToInt((float)contentPool.GuaranteedItems.Count / containersAmount);
        contentPool.RollItemsShareFactor = containersAmount == 0 ? 
            0 : Mathf.CeilToInt((float)contentPool.RollItems.Count / containersAmount);
        contentPool.MessagesShareFactor = terminalsAmount == 0 ?
            0 : Mathf.CeilToInt((float)contentPool.Messages.Count / terminalsAmount);
        var items = contentPool.GuaranteedItems.Keys.ToList();

        foreach (var thing in thingsWithContent)
        {
            thing.BuildingData.Content = Activator.CreateInstance(DataLibrary.ContentPropertyTypes[thing.Category]) as ContentGenerationData;
            thing.BuildingData.Content.RedistributeContent(contentPool);
        }
    }

    private void FillContentPool(StructureTypeEnum type, ContentPool contentPool)
    {
        var structureCategory = DataLibrary.StructureCategories[type];
        var specData = DataLibrary.SpecificStructureContent[type];
        var overallData = DataLibrary.OverallStructureContent[structureCategory];

        foreach (var item in specData.Items)
        {
            var itemType = item.Key;
            var itemData = item.Value;
            if (MathHelper.TryChance(itemData.SpawnChance))
                contentPool.GuaranteedItems.Add(itemType, Random.Range(itemData.MinAmount, itemData.MaxAmount + 1));
        }

        foreach (var item in overallData.Items)
        {
            var itemType = item.Key;
            var itemData = item.Value;
            if (MathHelper.TryChance(itemData.SpawnChance))
                contentPool.RollItems.Add(itemType, Random.Range(itemData.MinAmount, itemData.MaxAmount + 1));
        }

        foreach (var message in specData.Messages)
        {
            contentPool.Messages.Add(message);
        }
    }

    private void PlaceGathering(GatheringObjectGenerationData data)
    {
        var tileInfo = data.InitTile;
        var tile = GetTile(tileInfo.X, tileInfo.Y);
        Engine.CreateBuilding(data.Type, ThingOrientation.E, tile);
    }

    private void PlaceBuilding(BuildingGenerationData data)
    {
        var tileInfo = data.InitTile;
        var tile = GetTile(tileInfo.X, tileInfo.Y);
        var building = Engine.CreateBuilding(data.Type, data.Orientation, tile);
        if (data.Content != null) data.Content.ApplyContent(building.Property);

    }

    private void PlaceWall(WallGenerationData data)
    {
        var tileInfo = data.InitTile;
        var tile = GetTile(tileInfo.X, tileInfo.Y);
        Engine.CreateWall(tile,data.Type);
    }

    private bool CanPlaceObject(Tile tile, int width, int height)
    {
        var x = tile.X;
        var y = tile.Y;
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                var t = GetTile(x + i, y + j);
                if (t == null || t.Building != null) return false;
            }
        }

        return true;
    }

    private void InitChunks()
    {
        var chunkSize = 8;
        ChunkXAmount = Mathf.CeilToInt((float)Width / chunkSize);
        ChunkYAmount = Mathf.CeilToInt((float)Height / chunkSize);
        ChunksArray = new Chunk[ChunkXAmount, ChunkYAmount];
        for (int i = 0; i < ChunkXAmount; i++)
        {
            for (var j = 0; j < ChunkYAmount; j++)
            {
                var start = new Vector2Int(i * chunkSize, j * chunkSize);
                var end = new Vector2Int(Mathf.Min(start.x + chunkSize, Width), Mathf.Min(start.y + chunkSize, Height));
                var chunk = CreateChunk(start, end);
                chunk.X = i; 
                chunk.Y = j;
                if (i == 0 || i == ChunkXAmount - 1 || j == 0 || j == ChunkYAmount - 1) chunk.IsBoundary = true;
                else chunk.IsBoundary = false;
                chunk.RecalculateTiles();
                Chunks.Add(chunk);
                ChunksArray[i, j] = chunk;
            }
        }
    }

    public IEnumerable<Chunk> GetChunkNeighbours(Chunk chunk)
    {
        int[] rowOffsets = { -1, 1, 0, 0, -1, -1, 1, 1 };
        int[] colOffsets = { 0, 0, -1, 1, -1, 1, -1, 1 };
        for (int i = 0; i < rowOffsets.Length; i++)
        {
            int newRow = chunk.X + rowOffsets[i];
            int newCol = chunk.Y + colOffsets[i];

            if (newRow >= ChunkYAmount || newRow < 0 || newCol >= ChunkXAmount || newCol < 0) continue;
            var neighbour = ChunksArray[newRow, newCol];
            if (neighbour != null)
            {
                yield return neighbour;
            }
        }
    }

    private Chunk CreateChunk(Vector2Int start, Vector2Int end)
    {
        var chunk = new Chunk();
        chunk.Width = end.x - start.x;
        chunk.Height = end.y - start.y;
        for (int i = start.x; i < end.x; i++)
        {
            for (int j = start.y; j < end.y; j++)
            {
                var tile = Tiles[i, j];
                tile.Chunk = chunk;
                chunk.Tiles.Add(tile);
            }
        }
        return chunk;
    }

}

