using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Main.SaveData
{
    public class BuildingGenerationData : ThingGenerationData
    {
        public override ThingCategoryEnum ObjectCategory => ThingCategoryEnum.Building;

        public BuildingTypeEnum Type;

        public ContentGenerationData Content;
    }
}