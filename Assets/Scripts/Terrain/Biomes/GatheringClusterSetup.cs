using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Terrain
{
    public class GatheringClusterSetup
    {
        public ClusterGatheringsGenerationType GenerationType;

        public List<ThingTypeEnum> GatheringTypes;

        public List<int> GatheringAmounts;

        public IEnumerable<KeyValuePair<ThingTypeEnum, int>> GetGatherings()
        {
            for (int i = 0; i< GatheringTypes.Count; i++)
            {
                yield return new KeyValuePair<ThingTypeEnum, int>(GatheringTypes[i], GatheringAmounts[i]);
            }
        }
    }
}
