using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Main.SaveData
{
    public class GatheringObjectSaveData : ObjectSaveData
    {
        public override ThingCategoryEnum ObjectCategory => ThingCategoryEnum.GatheringObject;

        public ThingTypeEnum Type;
    }
}
