using Assets.Scripts.Terrain;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class TilemapHelper
{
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

    public static IEnumerable<Tile> GetRoomTilesIfPossible(Tile tile)
    {
        yield return null;
    }
}
