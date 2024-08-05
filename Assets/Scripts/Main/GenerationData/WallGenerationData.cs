using Assets.Scripts.Main.SaveData;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Main.SaveData
{
    public class WallGenerationData : BuildingGenerationData
    {
        public override ThingCategoryEnum ObjectCategory => ThingCategoryEnum.Wall;
    }
}