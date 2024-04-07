using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class World
{
    public static MapTileInfo[,] MapTiles;

    public static List<WorldTile> GeneratedTiles = new List<WorldTile>();

    public static int Width, Height;
}
