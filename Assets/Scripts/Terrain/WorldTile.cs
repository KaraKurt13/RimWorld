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

    public List<Structure> Structures = new List<Structure>();

    private int _widthOffset, _heightOffset;

    private int Width, Height;

    /// <summary>
    /// Returns tile of certain cell coordinates
    /// </summary>
    /// <param name="x">X cell cordinate</param>
    /// <param name="y">Y cell coordinate</param>
    /// <returns></returns>
    public Tile GetTile(int x, int y)
    {
        x = x + _widthOffset;
        y = y + _heightOffset;
        if (x >= Width || x < 0 || y >= Height || y < 0) return null;
        return Tiles[x,y];
    }

    /// <summary>
    /// Return tile of certain world position
    /// </summary>
    /// <param name="position">World position</param>
    /// <returns></returns>
    public Tile GetTile(Vector2 position)
    {
        var tilePos = Engine.Terrain.Ground.WorldToCell(position);
        var x = tilePos.x + _widthOffset;
        var y = tilePos.y + _heightOffset;
        if (x >= Width || x < 0 || y >= Height || y < 0) return null;
        return Tiles[x, y];
    }

    public IEnumerable<Tile> GetTilesCircle(Tile centerTile, int radius)
    {
        var x = radius;
        var y = 0;
        var radiusError = 1 - x;
        var centerVector = new Vector2Int(centerTile.X, centerTile.Y);
        var centerX = centerVector.x;
        var centerY = centerVector.y;
        while (x >= y)
        {
            var startX = -x + centerX;
            var endX = x + centerX;
          
            foreach (var tile in DrawLine(startX, endX, y + centerY))
            {
                yield return tile;
            }

            if (y != 0)
            {
                foreach (var tile in DrawLine(startX, endX, -y + centerY))
                {
                    yield return tile;
                }
            }

            y++;
            if (radiusError < 0)
            {
                radiusError += 2 * y + 1;
            }
            else
            {
                if (x >= y)
                {
                    startX = -y + 1 + centerX;
                    endX = y - 1 + centerX;
                    foreach (var tile in DrawLine(startX, endX, x + centerY))
                    {
                        yield return tile;
                    }

                    foreach (var tile in DrawLine(startX, endX, -x + centerY))
                    {
                        yield return tile;
                    }     
                }
                if (radiusError < 0)
                {
                    radiusError += 2 * y + 1;
                }
                else
                {
                    x--;
                    radiusError += 2 * (y - x) + 1;
                }
            }
        }
    }

    private IEnumerable<Tile> DrawLine(int x0, int x1, int y)
    {
        for (int i = x0; i <= x1; i++)
        {
            yield return GetTile(i, y);
        }
    }

    public void UpdateFog()
    {
        Debug.Log(GetTilesCircle(GetTile(0, 0), 6).Count());
        foreach (var tile in GetTilesCircle(GetTile(0, 0), 6))
        {
            var fogTilebase = Engine.Resources.TileSprites.Fog;
            Engine.Terrain.Fog.SetTile(new Vector3Int(tile.X, tile.Y), fogTilebase);
        }
    }

    public void InitTerrain()
    {
        Width = WorldSettings.MapWidth;
        Height = WorldSettings.MapHeight;
        Tiles = new Tile[Width, Height];
        _widthOffset = Width / 2;
        _heightOffset = Height / 2;
        var groundTerrain = Engine.Terrain.Ground;
        for(int i = 0; i < Width; i++)
        {
            for(int j = 0; j < Height; j++)
            {
                var tile = new Tile();
                var randomGround = Engine.TileSprites.GetRandom();
                var x = i - _widthOffset;
                var y = j - _heightOffset;
                tile.X = x;
                tile.Y = y;
                tile.GroundType = GrountTypeEnum.Dirt;
                tile.Center = Engine.Terrain.Ground.GetCellCenterWorld(new Vector3Int(x, y));
                tile.WorldTile = this;
                Tiles[i, j] = tile;
                groundTerrain.SetTile(new Vector3Int(x,y,0), randomGround);
            }
        }

        GenerateLandscape();
        //InitFog();
        UpdateFog();
        Engine.CreateStructure();
    }

    private void GenerateLandscape() //standart: scale = 30, octaves = 3, persistence = 0.05, lacunarity = 8f, noisevalue = 0.65f
    {
        var texture = new Texture2D(Width, Height);
        var stoneTilebase = Engine.Resources.BiomeResources.BasicStone;
        var offset = new Vector2();
        var scale = 30f;
        var octaves = 3;
        var persistence = 0.05f;
        var lacunarity = 8f;
        Engine.Terrain.lacunarity.text = "lacunarity = " + lacunarity;
        Engine.Terrain.persistence.text = "persistence = " + persistence;
        for(int x = 0; x < Width; x++)
        {
            for(int y = 0; y < Height; y++)
            {
                var sampleX = (x + offset.x) / scale;
                var sampleY = (y + offset.y) / scale;

                var noiseValue = 0f;
                var amplitude = 1f;
                var frequency = 1f;

                for(int i = 0; i < octaves; i++)
                {
                    float perlinValue = Mathf.PerlinNoise((sampleX * frequency), (sampleY * frequency));
                    noiseValue += perlinValue * amplitude;
                    amplitude *= persistence;
                    frequency *= lacunarity;
                }
                Color color = new Color(noiseValue, noiseValue, noiseValue);
                texture.SetPixel(x, y, color);

                if (noiseValue > 0.65)
                {
                    Engine.CreateWall(GetTile(x-_widthOffset,y-_heightOffset),BuildingTypeEnum.RockWall,Engine.Resources.BiomeResources.BasicStone);
                }

            }
        }
        texture.Apply();
        Engine.Terrain.noise.texture = texture;
    }

    private void InitFog()
    {
        var fogTilemap = Engine.Terrain.Fog;
        var fogTilebase = Engine.Resources.TileSprites.Fog;

        for (int i = 0; i < Width; i++)
        {
            for (int j = 0; j < Height; j++)
            {
                var x = i - _widthOffset;
                var y = j - _heightOffset;
                var tilePos = new Vector3Int(x, y, 0);
                fogTilemap.SetTile(tilePos, fogTilebase);
            }
        }
    }

}
