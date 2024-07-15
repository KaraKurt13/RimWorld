using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class CraftingStation : Property
    {
        public override PropertyTypeEnum Type => PropertyTypeEnum.CraftingStation;

        public List<ItemTypeEnum> CraftableItems { get; set; }
    }
}
