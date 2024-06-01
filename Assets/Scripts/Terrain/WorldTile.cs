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

public class WorldTile
{
    public Engine Engine;

    private Tile[,] Tiles;

    private Chunk[,] ChunksArray;

    public List<Chunk> Chunks = new();

    public int ChunkXAmount, ChunkYAmount;

    public List<Structure> Structures = new List<Structure>();

    public List<GatheringObjectType> GatheringObjects = new List<GatheringObjectType>();

    public BiomeTypeEnum BiomeType;

    private int _widthOffset, _heightOffset;

    private int Width, Height;

    private int _visionBlockLayer;

    /// <summary>
    /// Returns tile of certain cell coordinates
    /// </summary>
    /// <param name="x">X cell cordinate</param>
    /// <param name="y">Y cell coordinate</param>
    /// <returns></returns>
    public Tile GetTile(int x, int y)
    {
        x = x + _widthOffset;
        y = y + _heightOffset;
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
        var tilePos = Engine.Terrain.Ground.WorldToCell(position);
        var x = tilePos.x + _widthOffset;
        var y = tilePos.y + _heightOffset;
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
                    yield return GetTile(centerTile.X + x, centerTile.Y + y);
    }

    public void UpdatePlayerVision()
    {
        var player = Engine.Player;
        var visionRange = player.VisionRange;
        var fogTilebase = DataLibrary.TileSprites.Fog;

        foreach (var tile in GetAllTiles().Where(x => x.Visibility == TileVisibility.Visible))
        {
            tile.Visibility = TileVisibility.Fog;
            tile.UpdateVisibility();
            Engine.Terrain.Fog.SetTile(new Vector3Int(tile.X, tile.Y), fogTilebase);
        }
        var currentTile = player.CurrentTile;
        var pos = currentTile.Center;
        var visionTiles = GetTilesCircle(currentTile, visionRange).Where(t => t != null);

        foreach (var tile in visionTiles)
        {
            var hit = Physics2D.Linecast(pos, tile.Center, _visionBlockLayer);

            if (hit.collider != null)
            {
                tile.Visibility = TileVisibility.Fog;
                tile.UpdateVisibility();
                Engine.Terrain.Fog.SetTile(new Vector3Int(tile.X, tile.Y), fogTilebase);

                var hitTile = GetTile(Vector2.MoveTowards(hit.point, pos, -0.01f));
                if (hitTile.Visibility != TileVisibility.Visible)
                {
                    hitTile.Visibility = TileVisibility.Visible;
                    Engine.Terrain.Fog.SetTile(new Vector3Int(hitTile.X, hitTile.Y), null);
                    hitTile.UpdateVisibility();
                }
                continue;
            }

            tile.Visibility = TileVisibility.Visible;
            Engine.Terrain.Fog.SetTile(new Vector3Int(tile.X, tile.Y), null);
            tile.UpdateVisibility();
        }
    }

    public void InitTerrain()
    {
        Width = WorldSettings.MapWidth;
        Height = WorldSettings.MapHeight;
        Tiles = new Tile[Width, Height];
        _widthOffset = Width / 2;
        _heightOffset = Height / 2;
        _visionBlockLayer = LayerMask.GetMask("VisionBlock");
        var worldTileData = GameManager.CurrentWorldTile;

        PlaceGroundTiles(worldTileData);
        PlaceObjects(worldTileData);
        InitChunks();
        InitRooms();
    }

    public void InitRooms()
    {
        var wallTiles = GetAllTiles().Where(o => o.Object is Building building && building.BuildingType.IsRoomBoundary).ToList();
        if (wallTiles.Count() == 0) return;

        var chunksWithBuildings = wallTiles.Select(t => t.Chunk).Distinct().ToList();
        var uncheckedChunks = new HashSet<Chunk>(Chunks.Except(chunksWithBuildings));
        var undefinedChunks = new HashSet<Chunk>();
        
        // Cicle for every non-building chunk
        while (uncheckedChunks.Count() > 0)
        {
            var chunkToCheck = uncheckedChunks.First();
            var queue = new Queue<Chunk>();
            queue.Enqueue(chunkToCheck);

            // Cicle for random chunk, that must be checked for being connected with
            bool isRoom = true;
            while (queue.Count() > 0)
            {
                Chunk currentChunk = queue.Dequeue();
                if (currentChunk.IsBoundary)
                {
                    isRoom = false;
                }
                undefinedChunks.Add(currentChunk);
                uncheckedChunks.Remove(currentChunk);

                var neighbours = GetChunkNeighbours(currentChunk).Where(c => !undefinedChunks.Contains(c) && !chunksWithBuildings.Contains(c) && !queue.Contains(c));
                foreach (var neighbour in neighbours)
                {
                    queue.Enqueue(neighbour);
                }
            }

            if (isRoom)
            {
                foreach (var chunk in undefinedChunks)
                {
                    chunksWithBuildings.Add(chunk);
                }
            }
            undefinedChunks.Clear();
        }

        var uncheckedTiles = chunksWithBuildings.SelectMany(c => c.Tiles).Except(wallTiles).ToList();
        var undefinedTiles = new HashSet<Tile>();
        List<Room> rooms = new();

        while (uncheckedTiles.Count() > 0)
        {
            var tileToCheck = uncheckedTiles.First();
            var queue = new Queue<Tile>();
            queue.Enqueue(tileToCheck);

            // Cicle for random chunk, that must be checked for being connected with
            bool isRoom = true;
            while (queue.Count() > 0)
            {
                Tile currentTile = queue.Dequeue();
                var neighbours = currentTile.GetAllNeighbours();
                if (neighbours.Any(n => !chunksWithBuildings.Contains(n.Chunk)))
                {
                    isRoom = false;
                }
                undefinedTiles.Add(currentTile);
                uncheckedTiles.Remove(currentTile);

                foreach (var neighbour in neighbours.Where(n => uncheckedTiles.Contains(n) && !queue.Contains(n)))
                {
                    queue.Enqueue(neighbour);
                }
            }

            if (isRoom)
            {
                var roomBoundaries = undefinedTiles.SelectMany(t => t.GetAllNeighbours()
                .Where(o => o.Object is Building building && building.BuildingType.IsRoomBoundary))
                    .Distinct()
                    .ToList();
                var room = CreateRoom(undefinedTiles.ToList(), roomBoundaries);
                rooms.Add(room);
            }
            undefinedTiles.Clear();
        }
    }

    public Room CreateRoom(List<Tile> roomTiles, List<Tile> roomBoundaries)
    {
        var room = new Room();
        room.Engine = Engine;
        room.Tiles = roomTiles;
        room.Boundaries = roomBoundaries;
        room.Chunks = roomTiles.Select(t => t.Chunk)
            .Union(roomBoundaries.Select(t => t.Chunk))
            .Distinct()
            .ToList();
        Debug.Log(room);
        foreach (var tile in room.Tiles)
        {
            tile.RelatedRooms.Add(room);
        }

        foreach (var tile in room.Boundaries)
        {
            tile.RelatedRooms.Add(room);
        }
        //Debug.Log("Room = Tiles: " + room.Tiles.Count + " = Boundaries: " + room.Boundaries.Count + " = Chunks: " + room.Chunks.Count);
        return room;
    }

    public Room MergeTilesIntoRoom(List<Tile> tiles)
    {
        var boundaries = tiles.SelectMany(t => t.GetAllNeighbours()).
            Where(o => o.Object is Building building && building.BuildingType.IsRoomBoundary)
            .Distinct()
            .ToList();
        var rooms = tiles.SelectMany(t => t.RelatedRooms).Distinct().ToList();
        foreach (var room in rooms)
        {
            room.Destroy();
        }
        var newRoom = CreateRoom(tiles, boundaries);
        return newRoom;
    }

    public void DestroyWallObject(Tile tile)
    {
        Engine.Terrain.Walls.SetTile(new Vector3Int(tile.X, tile.Y, 0), null);
    }

    private void PlaceGroundTiles(WorldTileSaveData data)
    {
        var groundTerrain = Engine.Terrain.Ground;
        var floorTerrain = Engine.Terrain.Floor;
        for (int i = 0; i < Width; i++) 
        {
            for (int j = 0; j < Height; j++) 
            {
                var tile = new Tile();
                var tileData = data.Tiles[i, j];

                var x = i - _widthOffset;
                var y = j - _heightOffset;



                tile.X = x;
                tile.Y = y;
                tile.Center = Engine.Terrain.Ground.GetCellCenterWorld(new Vector3Int(x, y));
                tile.WorldTile = this;
                Tiles[i, j] = tile;
                groundTerrain.SetTile(new Vector3Int(x, y, 0), DataLibrary.TileSprites.GroundTiles[tileData.GroundType]);

                if (tileData.FloorType != FloorTypeEnum.None)
                {
                    var floorType = DataLibrary.TileSprites.FloorTiles[tileData.FloorType];
                    floorTerrain.SetTile(new Vector3Int(tile.X, tile.Y, 0), floorType);
                }
            }
        }
    }

    private void PlaceObjects(WorldTileSaveData data)
    {
        foreach (var objData in data.Objects)
        {
            switch (objData.ObjectType)
            {
                case ObjectTypeEnum.Building:
                    PlaceBuilding((BuildingSaveData)objData);
                    break;
                case ObjectTypeEnum.DroppedItem:
                    PlaceDroppedItem((DroppedItemSaveData)objData);
                    break;
                case ObjectTypeEnum.GatheringObject:
                    PlaceGathering((GatheringObjectSaveData)objData);
                    break;
                case ObjectTypeEnum.Wall:
                    PlaceWall((WallSaveData)objData);
                    break;
                case ObjectTypeEnum.Trader:
                    break;
            }
        }
    }

    private void PlaceGathering(GatheringObjectSaveData data)
    {
        var tileInfo = data.InitTile;
        var tile = GetTile(tileInfo.X - _widthOffset, tileInfo.Y - _heightOffset);
        Engine.CreateGatheringObject(data.Type, tile);
    }

    private void PlaceBuilding(BuildingSaveData data)
    {
        var tileInfo = data.InitTile;
        var tile = GetTile(tileInfo.X - _widthOffset, tileInfo.Y - _heightOffset);
        Engine.CreateBuilding(data.Type, data.Orientation, tile);
    }

    private void PlaceWall(WallSaveData data)
    {
        var tileInfo = data.InitTile;
        var tile = GetTile(tileInfo.X - _widthOffset, tileInfo.Y - _heightOffset);
        Engine.CreateWall(tile, data.Type);
    }

    private void PlaceDroppedItem(DroppedItemSaveData data)
    {
        var tileInfo = data.InitTile;
        var tile = GetTile(tileInfo.X - _widthOffset, tileInfo.Y - _heightOffset);
        Engine.CreateDroppedItem(data.Type, data.Amount, tile);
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
                if (t == null || t.Object != null) return false;
            }
        }

        return true;
    }

    private void InitFog()
    {
        var fogTilemap = Engine.Terrain.Fog;
        var fogTilebase = DataLibrary.TileSprites.Fog;

        for (int i = 0; i < Width; i++)
        {
            for (int j = 0; j < Height; j++)
            {
                var x = i - _widthOffset;
                var y = j - _heightOffset;
                var tilePos = new Vector3Int(x, y, 0);

                fogTilemap.SetTile(tilePos, fogTilebase);
            }
        }
    }

    private void InitChunks()
    {
        var chunkSize = 2;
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
                Chunks.Add(chunk);
                ChunksArray[i, j] = chunk;
            }
        }
    }

    private IEnumerable<Chunk> GetChunkNeighbours(Chunk chunk)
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

