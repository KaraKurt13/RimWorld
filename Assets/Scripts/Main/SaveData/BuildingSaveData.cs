using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Main.SaveData
{
    public class BuildingSaveData : ObjectSaveData
    {
        public override ObjectTypeEnum ObjectType => ObjectTypeEnum.Building;

        public BuildingTypeEnum Type;

        public ItemsContainerSaveData ItemsContainerData;
    }
}