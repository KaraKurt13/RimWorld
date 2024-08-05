using Assets.Scripts.Terrain;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Main.SaveData
{
    public class TileGenerationData
    {
        public FloorTypeEnum FloorType;

        public ThingGenerationData Object;

        public GroundTypeEnum GroundType;

        public RoofTypeEnum RoofType;

        public int X, Y;

        public bool IsReservedForStructure = false;
    }
}