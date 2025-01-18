using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Main.SaveData
{
    public class GatheringObjectGenerationData : ThingGenerationData
    {
        public override ThingCategoryEnum ObjectCategory => ThingCategoryEnum.GatheringObject;

        public BuildingTypeEnum Type;
    }
}
