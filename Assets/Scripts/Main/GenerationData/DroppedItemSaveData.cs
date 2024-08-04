using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Main.SaveData
{
    public class DroppedItemSaveData : ObjectSaveData
    {
        public override ThingCategoryEnum ObjectCategory => ThingCategoryEnum.DroppedItem;

        public ItemTypeEnum Type;

        public int Amount;
    }
}
