using Assets.Scripts.Terrain;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Main.SaveData
{
    public class WorldTileGenerationData
    {
        public TileGenerationData[,] Tiles;

        public List<ThingGenerationData> Objects = new();

        public List<TileGenerationData> WireObjects = new();

        public List<StructureGenerationData> StructuresData = new();

        public BiomeTypeEnum BiomeType;
        
        public int MinTemperature, MaxTemperature;

        public TerrainTypeEnum TerrainType;

        public Vector2Int PlayerSpawnPoint;

        public float Seed;

        public bool CanPlaceObject(TileGenerationData tile, int width, int height)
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

        public IEnumerable<TileGenerationData> GetAllTiles()
        {
            for (int i = 0; i < WorldSettings.MapHeight; i++)
            {
                for (int j = 0; j < WorldSettings.MapWidth; j++)
                {
                    yield return Tiles[i, j];
                }
            }
        }

        public IEnumerable<TileGenerationData> GetTilesCircle(TileGenerationData centerTile, int radius) // CHANGE LATER
        {
            for (int y = -radius; y <= radius; y++)
                for (int x = -radius; x <= radius; x++)
                    if (x * x + y * y <= radius * radius)
                        yield return GetTile(centerTile.X + x, centerTile.Y + y);
        }

        public TileGenerationData GetTile(int x, int y)
        {
            if (x >= WorldSettings.MapWidth || x < 0 || y >= WorldSettings.MapHeight || y < 0) return null;
            return Tiles[x, y];
        }
    }
}