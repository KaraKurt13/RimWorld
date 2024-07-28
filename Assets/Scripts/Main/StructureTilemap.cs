using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class StructureTilemap : MonoBehaviour
{
    public Tilemap Floor, Walls, Objects, Roof;

    public IEnumerable<Tilemap> GetAllTilemaps()
    {
        yield return Floor;
        yield return Walls;
        yield return Objects;
    }

    public BoundsInt GetCombinedBounds()
    {
        BoundsInt combinedBounds = Walls.cellBounds;
        foreach (var tilemap in GetAllTilemaps()) 
        {
            var min = Vector3Int.Min(combinedBounds.min, tilemap.cellBounds.min);
            var max = Vector3Int.Max(combinedBounds.max, tilemap.cellBounds.max);
            combinedBounds = new BoundsInt(min, max);
        }
        return combinedBounds;
    }
}
