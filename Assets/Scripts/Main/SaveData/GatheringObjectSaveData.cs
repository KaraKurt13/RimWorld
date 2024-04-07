using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Main.SaveData
{
    public class GatheringObjectSaveData : ObjectSaveData
    {
        public override ObjectTypeEnum ObjectType => ObjectTypeEnum.GatheringObject;

        public GatheringObjectTypeEnum Type;
    }
}
