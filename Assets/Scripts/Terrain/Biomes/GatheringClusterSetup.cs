using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Terrain
{
    public class GatheringClusterSetup
    {
        public ClusterGatheringsGenerationType GenerationType;

        public List<GatheringObjectTypeEnum> GatheringTypes;

        public List<int> GatheringAmounts;

        public IEnumerable<KeyValuePair<GatheringObjectTypeEnum, int>> GetGatherings()
        {
            for (int i = 0; i< GatheringTypes.Count; i++)
            {
                yield return new KeyValuePair<GatheringObjectTypeEnum, int>(GatheringTypes[i], GatheringAmounts[i]);
            }
        }
    }
}
