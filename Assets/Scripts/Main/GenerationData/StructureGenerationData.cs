using Assets.Scripts.Objects;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Main.SaveData
{
    public class StructureGenerationData
    {
        public List<TileSaveData> Tiles = new();

        public TileSaveData Center;

        public List<BuildingSaveData> Buildings = new();
    }
}