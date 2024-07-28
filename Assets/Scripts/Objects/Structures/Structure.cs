using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets.Scripts.Objects
{
    public class Structure
    {
        public string Name;

        public List<Tile> ObjectTiles = new List<Tile>();

        public List<Tile> FloorTiles = new List<Tile>();

        public List<Tile> RoofTiles = new List<Tile>();

        public StructureTypeEnum Type;
    }
}