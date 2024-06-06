using Assets.Scripts.Terrain;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class TilemapHelper
{
    public static Engine Engine;

    public static IEnumerable<Tile> GetConnectedWalls(Tile tile)
    {
        var queue = new Queue<Tile>();
        var checkedTiles = new HashSet<Tile>();
        queue.Enqueue(tile);
        while (queue.Count > 0)
        {
            var tileToCheck = queue.Dequeue();
            var neighbours = tileToCheck.GetOrthogonalNeighbours()
                .Where(t => t.Object != null 
                && t.Object is Building building 
                && building.BuildingType.IsRoomBoundary
                && !checkedTiles.Contains(t)
                && !queue.Contains(t));

            checkedTiles.Add(tileToCheck);
            yield return tileToCheck;

            foreach (var neighbour in neighbours)
            {
                queue.Enqueue(neighbour);
            }
        }
    }

    public static Room CreateRoomIfPossible(IEnumerable<Tile> wallTiles)
    {
        if (wallTiles.Count() < 8) return null;

        var possibleRoomChunks = GetSurroundedChunks(wallTiles.Select(t => t.Chunk).Distinct()).ToHashSet();

        var uncheckedTiles = possibleRoomChunks.SelectMany(c => c.Tiles).Except(wallTiles).ToHashSet();
        var undefinedTiles = new HashSet<Tile>();
        List<Room> rooms = new();

        while (uncheckedTiles.Count() > 0)
        {
            var tileToCheck = uncheckedTiles.First();
            var queue = new HashSet<Tile>();
            queue.Add(tileToCheck);

            // Cicle for random chunk, that must be checked for being connected with
            bool isRoom = true;
            while (queue.Count() > 0)
            {
                Tile currentTile = queue.First();
                queue.Remove(currentTile);
                var neighbours = currentTile.GetAllNeighbours();
                if (neighbours.Any(n => !possibleRoomChunks.Contains(n.Chunk)))
                {
                    isRoom = false;
                }
                undefinedTiles.Add(currentTile);
                uncheckedTiles.Remove(currentTile);

                foreach (var neighbour in neighbours.Where(n => uncheckedTiles.Contains(n) && !queue.Contains(n)))
                {
                    queue.Add(neighbour);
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

        return null;

    }

    public static IEnumerable<Chunk> GetSurroundedChunks(IEnumerable<Chunk> boundaryChunks)
    {
        var totalChunks = boundaryChunks.ToHashSet();
        var uncheckedChunks = new HashSet<Chunk>(Engine.CurrentWorld.Chunks.Except(totalChunks));
        var undefinedChunks = new HashSet<Chunk>();

        while (uncheckedChunks.Count() > 0)
        {
            var chunkToCheck = uncheckedChunks.First();
            var queue = new HashSet<Chunk>();
            queue.Add(chunkToCheck);

            var isEnclosed = true;
            while (queue.Count() > 0)
            {
                Chunk currentChunk = queue.First();
                queue.Remove(currentChunk);
                if (currentChunk.IsBoundary)
                {
                    isEnclosed = false;
                }
                undefinedChunks.Add(currentChunk);
                uncheckedChunks.Remove(currentChunk);

                var neighbours = Engine.CurrentWorld.GetChunkNeighbours(currentChunk)
                    .Where(c => !undefinedChunks.Contains(c)
                    && !totalChunks.Contains(c)
                    && !queue.Contains(c));
                foreach (var neighbour in neighbours)
                {
                    queue.Add(neighbour);
                }
            }

            if (isEnclosed)
            {
                foreach (var chunk in undefinedChunks)
                {
                    totalChunks.Add(chunk);
                }
            }

            undefinedChunks.Clear();
        }

        return totalChunks;
    }

    public static  Room CreateRoom(List<Tile> roomTiles, List<Tile> roomBoundaries)
    {
        var room = new Room();
        room.Engine = Engine;
        room.Tiles = roomTiles;
        room.Boundaries = roomBoundaries;
        room.Chunks = roomTiles.Select(t => t.Chunk)
            .Union(roomBoundaries.Select(t => t.Chunk))
            .Distinct()
            .ToList();
        foreach (var tile in room.Tiles)
        {
            tile.RelatedRooms.Add(room);
        }

        foreach (var tile in room.Boundaries)
        {
            tile.RelatedRooms.Add(room);
        }

        return room;
    }
}
