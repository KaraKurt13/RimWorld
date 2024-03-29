using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Linq;
using Assets.Scripts.Terrain;
using System;
using Random = UnityEngine.Random;
using Unity.VisualScripting;

public class WorldTile
{
    public Engine Engine;

    private Tile[,] Tiles;

    public List<Structure> Structures = new List<Structure>();

    public List<GatheringObjectType> GatheringObjects = new List<GatheringObjectType>();

    public BiomeTypeEnum BiomeType;

    private int _widthOffset, _heightOffset;

    private int Width, Height;

    private int _visionBlockLayer;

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
        return Tiles[x, y];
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

    public IEnumerable<Tile> GetAllTiles()
    {
        for (int i = 0; i < Width; i++)
        {
            for (int j = 0; j < Height; j++)
            {
                yield return Tiles[i, j];
            }
        }
    }

    public IEnumerable<Tile> GetTilesCircle(Tile centerTile, int radius) // CHANGE LATER
    {
        for (int y = -radius; y <= radius; y++)
            for (int x = -radius; x <= radius; x++)
                if (x * x + y * y <= radius * radius)
                    yield return GetTile(centerTile.X + x, centerTile.Y + y);
    }

    public void UpdatePlayerVision()
    {
        var player = Engine.Player;
        var visionRange = player.VisionRange;
        var fogTilebase = Engine.Resources.TileSprites.Fog;

        foreach (var tile in GetAllTiles().Where(x => x.Visibility == TileVisibility.Visible))
        {
            tile.Visibility = TileVisibility.Fog;
            tile.UpdateVisibility();
            Engine.Terrain.Fog.SetTile(new Vector3Int(tile.X, tile.Y), fogTilebase);
        }
        var currentTile = player.CurrentTile;
        var pos = currentTile.Center;
        var visionTiles = GetTilesCircle(currentTile, visionRange).Where(t => t != null);

        foreach (var tile in visionTiles)
        {
            var hit = Physics2D.Linecast(pos, tile.Center, _visionBlockLayer);

            if (hit.collider != null)
            {
                tile.Visibility = TileVisibility.Fog;
                tile.UpdateVisibility();
                Engine.Terrain.Fog.SetTile(new Vector3Int(tile.X, tile.Y), fogTilebase);

                var hitTile = GetTile(Vector2.MoveTowards(hit.point, pos, -0.01f));
                if (hitTile.Visibility != TileVisibility.Visible)
                {
                    hitTile.Visibility = TileVisibility.Visible;
                    Engine.Terrain.Fog.SetTile(new Vector3Int(hitTile.X, hitTile.Y), null);
                    hitTile.UpdateVisibility();
                }
                continue;
            }

            tile.Visibility = TileVisibility.Visible;
            Engine.Terrain.Fog.SetTile(new Vector3Int(tile.X, tile.Y), null);
            tile.UpdateVisibility();
        }
    }

    public void InitTerrain(BiomeTypeEnum biomeType, TerrainTypeEnum terrainType)
    {
        Width = WorldSettings.MapWidth;
        Height = WorldSettings.MapHeight;
        Tiles = new Tile[Width, Height];
        _widthOffset = Width / 2;
        _heightOffset = Height / 2;
        _visionBlockLayer = LayerMask.GetMask("VisionBlock");
        var groundTerrain = Engine.Terrain.Ground;

        var biomeSettings = Engine.DataLibrary.Biomes[biomeType];

        for (int i = 0; i < Width; i++)
        {
            for (int j = 0; j < Height; j++)
            {
                var tile = new Tile();
                var primaryGround = Engine.DataLibrary.TileSprites.GetGroundTile(biomeSettings.MainGround);
                var x = i - _widthOffset;
                var y = j - _heightOffset;
                tile.X = x;
                tile.Y = y;
                tile.GroundType = GroundTypeEnum.RedSand;
                tile.Center = Engine.Terrain.Ground.GetCellCenterWorld(new Vector3Int(x, y));
                tile.WorldTile = this;
                Tiles[i, j] = tile;
                groundTerrain.SetTile(new Vector3Int(x, y, 0), primaryGround);
            }
        }

        GenerateLandscape();
        GenerateGatherings();
        InitFog();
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
        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                var sampleX = (x + offset.x) / scale;
                var sampleY = (y + offset.y) / scale;

                var noiseValue = 0f;
                var amplitude = 1f;
                var frequency = 1f;

                for (int i = 0; i < octaves; i++)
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
                    Engine.CreateWall(GetTile(x - _widthOffset, y - _heightOffset), BuildingTypeEnum.RockWall, Engine.Resources.BiomeResources.BasicStone);
                }

            }
        }
        texture.Apply();
        Engine.Terrain.noise.texture = texture;
    }

    private void GenerateGatherings()
    {
        var biome = Engine.DataLibrary.Biomes[BiomeTypeEnum.RedWasteland];
        var clustersSetups = biome.GatheringClustersGroupSetups;
        var tiles = GetAllTiles().Where(it => it.Object == null).ToList();
        foreach (var clusterSetup in clustersSetups)
        {
            var clustersAmount = Random.Range(clusterSetup.ClustersMinAmount, clusterSetup.ClustersMaxAmount);

            GenerateGatheringClusterGroup(clusterSetup, clustersAmount, tiles);
        }
        Debug.Log("Gatherings generated");
        /*foreach (var gatheringSetup in settings.GatheringSetups)
        {
            GenerateGatheringObjects(gatheringSetup);
        }
        */
    }

    private void GenerateGatheringClusterGroup(GatheringClustersGroupSetup setup, int clustersAmount, List<Tile> tiles)
    {
        var possibleCenterTiles = tiles.Where(t => GetTilesCircle(t, 6).Count() > 40).ToList(); // Add some kind of calculation of required tiles

        for (int i = 0; i <= clustersAmount; i++)
        {
            var clusterCenter = possibleCenterTiles[Random.Range(0, possibleCenterTiles.Count())];
            possibleCenterTiles.Remove(clusterCenter);
            var clusterTiles = GenerateGatheringCluster(setup.ClusterSetup, tiles, clusterCenter);

            possibleCenterTiles.RemoveAll(t => clusterTiles.Contains(t));
            if (possibleCenterTiles.Count == 0) break;
            Debug.Log("Cluster group generated");
        }
    }

    private List<Tile> GenerateGatheringCluster(GatheringClusterSetup setup, List<Tile> tiles, Tile centerTile)
    {
        var generationType = setup.GenerationType; // Later add different generation depending on type
        var clusterTiles = GetTilesCircle(centerTile, 6).Where(t => t != null && t.Object == null);

        foreach (var gathering in setup.GetGatherings())
        {
            var type = gathering.Key;
            var amount = gathering.Value;
            var gatheringObject = Engine.DataLibrary.GatheringTypes[type];

            for (int i = 0; i <  amount; i++)
            {
                var tilesToPlaceObject = clusterTiles.Where(t => CanPlaceObject(t, gatheringObject.Width, gatheringObject.Height)).ToList();
                var tilesAmount = tilesToPlaceObject.Count;

                if (tilesAmount == 0) continue;

                var randomTile = tilesToPlaceObject[Random.Range(0, tilesAmount)];
                Engine.CreateGatheringObject(type, randomTile);
            }
        }
        Debug.Log("Cluster generated");
        return clusterTiles.ToList();
    }

    private bool CanPlaceObject(Tile tile, int width, int height)
    {
        var x = tile.X;
        var y = tile.Y;
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                var t = GetTile(x + i, y + j);
                if (t == null || t.Object != null) return false;
            }
        }

        return true;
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

