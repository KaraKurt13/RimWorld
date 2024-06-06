using Assets.Scripts.Terrain;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class TilemapHelper
{
    public static Engine Engine;

    public static IEnumerable<Chunk> GetRoomChunks()
    {
        yield return null;
    }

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

        var possibleRoomChunks = GetSurroundedChunks(wallTiles.Select(t => t.Chunk).Distinct());
        Debug.Log(GetSurroundedChunks(possibleRoomChunks).Count());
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

    public static IEnumerable<Tile> GetRoomTilesIfPossible(Tile tile)
    {
        yield return null;
    }
}
