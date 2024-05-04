using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Terrain
{
    public class Chunk
    {
        public List<Tile> Tiles = new();

        public int Width, Height;
    }
}