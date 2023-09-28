using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Linq;
using System;

public class WorldTile
{
    public Engine Engine;

    public Tile[,] Tiles;

    public Tilemap PrefabTilemap;

    public List<Structure> Structures = new List<Structure>();

    private int _widthOffset, _heightOffset;

    /// <summary>
    /// Returns tile of certain cell coordinates
    /// </summary>
    /// <param name="x">X cell cordinate</param>
    /// <param name="y">Y cell coordinate</param>
    /// <returns></returns>
    public Tile GetTile(int x, int y)
    {
        return Tiles[x+_widthOffset,y+_heightOffset];
    }

    /// <summary>
    /// Return tile of certain world position
    /// </summary>
    /// <param name="position">World position</param>
    /// <returns></returns>
    public Tile GetTile(Vector2 position)
    {
        var tilePos = Engine.Terrain.Ground.WorldToCell(position);
        return Tiles[tilePos.x + _widthOffset, tilePos.y + _heightOffset];
    }

    public void InitTerrain()
    {
        Tiles = new Tile[100, 100];
        _widthOffset = 100 / 2;
        _heightOffset = 100 / 2;
        for(int i = 0; i < 100; i++)
        {
            for(int j = 0; j < 100; j++)
            {
                var tile = new Tile();
                var randomGround = Engine.TileSprites.GetRandom();
                var x = i - _widthOffset;
                var y = j - _heightOffset;
                tile.X = x;
                tile.Y = y;
                tile.GroundType = GrountTypeEnum.Dirt;
                tile.Center = Engine.Terrain.Ground.GetCellCenterWorld(new Vector3Int(x, y));
                Tiles[i, j] = tile;
                Engine.Terrain.Ground.SetTile(new Vector3Int(x,y,0), randomGround);
            }
        }
        Engine.CreateStructure();
    }

    public void UpdateTileTexture()
    {

    }
}
