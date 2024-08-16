using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class CraftingStation : Property
    {
        public CraftingStation(ExpandoObject parameters, Thing thing) : base(parameters, thing)
        {
        }

        public override PropertyEnum Type => PropertyEnum.CraftingStation;

        public List<ItemTypeEnum> CraftableItems { get; private set; }

        public override PropertyCategoryEnum Category => PropertyCategoryEnum.CraftingStation;
    }
}
