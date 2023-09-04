using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Linq;

public class World : MonoBehaviour
{
    public Engine Engine;

    public Tile[,] Tiles;

    public Tilemap TileMap;

    public Tilemap PrefabTilemap;

    private int _widthOffset, _heightOffset;

    public Tile GetTile(int x, int y)
    {
        return Tiles[x+_widthOffset,y+_heightOffset];
    }

    public void InitTerrain()
    {
        var bounds = PrefabTilemap.cellBounds;
        Debug.Log(bounds.min + " " + bounds.max);
        var tiles = PrefabTilemap.GetTilesBlock(bounds);
        Tiles = new Tile[100, 100];
        _widthOffset = 100 / 2;
        _heightOffset = 100 / 2;
        for(int i = 0; i < 100; i++)
        {
            for(int j = 0; j < 100; j++)
            {
                var tile = new Tile();
                tile.TileBase = Engine.TileSprites.GetRandom();
                var x = i - _widthOffset;
                var y = j - _heightOffset;
                tile.X = x;
                tile.Y = y;
                tile.Type = TileTypeEnum.Ground;
                Tiles[i, j] = tile;
                TileMap.SetTile(new Vector3Int(x,y,0), tile.TileBase);
            }
        }
    }
}
