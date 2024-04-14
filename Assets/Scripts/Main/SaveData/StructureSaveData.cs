using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Main.SaveData
{
    public class StructureSaveData
    {
        public List<TileSaveData> Tiles = new();

        public TileSaveData StructureCenter;
    }
}