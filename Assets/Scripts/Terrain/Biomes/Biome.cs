using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Terrain
{
    public class Biome
    {
        public string Name;

        public string Description;

        public BiomeTypeEnum Type;

        public int AverageTemperature;

        public List<GatheringClustersGroupSetup> GatheringClustersGroupSetups;

        public BiomeTerrainType TerrainType;

        public TerrainGroundType MainGround, SecondaryGround;
    }
}
