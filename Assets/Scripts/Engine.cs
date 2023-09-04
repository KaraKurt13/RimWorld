using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Engine : MonoBehaviour
{
    public TileSprites TileSprites;

    public World World;

    private void Init()
    {
        World.InitTerrain();
    }

    public void Start()
    {
        Init();
    }
}
