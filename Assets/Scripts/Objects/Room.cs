using Assets.Scripts.Terrain;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Terrain
{
    public class Room
    {
        public List<Tile> Tiles = new();

        public List<Tile> Boundaries = new();

        public List<Chunk> Chunks = new();

        public void UpdateRoomDueToTileChange(Tile tile)
        {

        }

        public void Destroy()
        {

        }
    }
}