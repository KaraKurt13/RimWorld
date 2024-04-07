using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Main.SaveData
{
    public class DroppedItemSaveData : ObjectSaveData
    {
        public override ObjectTypeEnum ObjectType => ObjectTypeEnum.DroppedItem;

        public ItemTypeEnum Type;

        public int Amount;
    }
}
