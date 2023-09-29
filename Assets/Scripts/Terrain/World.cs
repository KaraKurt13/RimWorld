using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class World
{
    public static Engine Engine;

    public static List<WorldTile> WorldTiles;

    public static int Width, Height;

    public static void Init(Engine engine)
    {
        Engine = engine;
        // Init world
    }
}
