using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Terrain
{
    public class Biome
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public BiomeTypeEnum Type { get; set; }

        public int MinTemperature { get; set; } // At winter

        public int MaxTemperature { get; set; } // At summer

        public List<GatheringClustersGroupSetup> GatheringClustersGroupSetups { get; set; } = new();

        public TerrainTypeEnum TerrainType { get; set; }

        public GroundTypeEnum PrimaryGround { get; set; }
        public GroundTypeEnum SecondaryGround { get; set; }

        public BuildingTypeEnum BasicMineralType { get; set; }

        public List<MineralGenerationData> MineralsGenerationData { get; set; } = new();
    }
}
