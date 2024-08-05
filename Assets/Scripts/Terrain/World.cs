using Assets.Scripts.Main.SaveData;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class World
{
    public static MapTileInfo[,] MapTiles;

    public static List<WorldTileGenerationData> GeneratedTiles = new();

    public static int Width, Height;
}
