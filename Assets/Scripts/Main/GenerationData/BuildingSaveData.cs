using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Main.SaveData
{
    public class BuildingSaveData : ObjectSaveData
    {
        public override ThingCategoryEnum ObjectCategory => ThingCategoryEnum.Building;

        public ThingTypeEnum Type;

        public ItemsContainerSaveData ItemsContainerData;
    }
}