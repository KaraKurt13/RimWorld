using Assets.Scripts.Objects;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Main.SaveData
{
    public class StructureGenerationData
    {
        public List<TileGenerationData> Tiles = new();

        public TileGenerationData Center;

        public List<BuildingGenerationData> Buildings = new();
    }
}