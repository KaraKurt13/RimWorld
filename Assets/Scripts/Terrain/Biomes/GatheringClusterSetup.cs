using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Terrain
{
    public class GatheringClusterSetup
    {
        public ClusterGatheringsGenerationType GenerationType;

        public List<BuildingTypeEnum> GatheringTypes;

        public List<int> GatheringAmounts;

        public IEnumerable<KeyValuePair<BuildingTypeEnum, int>> GetGatherings()
        {
            for (int i = 0; i< GatheringTypes.Count; i++)
            {
                yield return new KeyValuePair<BuildingTypeEnum, int>(GatheringTypes[i], GatheringAmounts[i]);
            }
        }
    }
}
