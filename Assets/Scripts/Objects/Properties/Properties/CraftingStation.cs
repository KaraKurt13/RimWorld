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

        public override PropertyTypeEnum Type => PropertyTypeEnum.CraftingStation;

        public List<ItemTypeEnum> CraftableItems { get; private set; }
    }
}
