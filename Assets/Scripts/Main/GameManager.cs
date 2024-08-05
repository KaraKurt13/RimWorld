using Assets.Scripts.Main.SaveData;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class GameManager
{
    public static WorldTileGenerationData CurrentWorldTile;

    public static void GenerateNewWorldTile(int x, int y)
    {
        if (CurrentWorldTile != null)
        {
            World.GeneratedTiles.Add(CurrentWorldTile);
        }
        CurrentWorldTile = WorldGenerator.GenerateWorldTile(x,y);
        SceneManager.LoadScene("Game");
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
