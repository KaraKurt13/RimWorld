using Assets.Scripts.Terrain;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Main.SaveData
{
    public class WorldTileSaveData
    {
        public TileSaveData[,] Tiles;

        public List<StructureSaveData> Structures = new();

        public List<GatheringObjectSaveData> GatheringObjects = new();

        public List<BuildingSaveData> Buildings = new();

        public List<DroppedItemSaveData> DroppedItems = new();

        public List<ObjectSaveData> Objects = new();

        public BiomeTypeEnum BiomeType;

        public TerrainTypeEnum TerrainType;

        public float Seed;

        public bool CanPlaceObject(TileSaveData tile, int width, int height)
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

        public IEnumerable<TileSaveData> GetAllTiles()
        {
            for (int i = 0; i < WorldSettings.MapHeight; i++)
            {
                for (int j = 0; j < WorldSettings.MapWidth; j++)
                {
                    yield return Tiles[i, j];
                }
            }
        }

        public IEnumerable<TileSaveData> GetTilesCircle(TileSaveData centerTile, int radius) // CHANGE LATER
        {
            for (int y = -radius; y <= radius; y++)
                for (int x = -radius; x <= radius; x++)
                    if (x * x + y * y <= radius * radius)
                        yield return GetTile(centerTile.X + x, centerTile.Y + y);
        }

        public TileSaveData GetTile(int x, int y)
        {
            if (x >= WorldSettings.MapWidth || x < 0 || y >= WorldSettings.MapHeight || y < 0) return null;
            return Tiles[x, y];
        }
    }
}