using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.Terrain
{
    public class Chunk
    {
        public List<Tile> Tiles = new();

        public List<Tile> PrecipitationAffectedTiles = new();

        public int X, Y;

        public int Width, Height;

        public bool IsBoundary;

        public void RecalculateTiles()
        {
            PrecipitationAffectedTiles = Tiles.Where(t => t.RoofType == RoofTypeEnum.None && t.Building == null).ToList();
        }
    }
}