using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GameManager
{
    public static WorldTile CurrentWorldTile;

    public static void GenerateNewWorldTile(int x, int y)
    {
        if (CurrentWorldTile != null)
        {
            World.GeneratedTiles.Add(CurrentWorldTile);
        }
        CurrentWorldTile = WorldGenerator.GenerateWorldTile(x,y);
        Debug.Log("Load new map tile!");
    }

    public static void LoadExistingMapTile()
    {

    }

    public static void GenerateNewWorld()
    {
        WorldGenerator.GenerateWorld();
    }

    public static void LoadExistingWorld()
    {

    }
}
