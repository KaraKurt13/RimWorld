using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class CraftingStationPropertyType : PropertyType
    {
        public override PropertyTypeEnum Type => PropertyTypeEnum.CraftingStation;

        public List<ItemTypeEnum> CraftableItems { get; set; } = new();

        public override void InitProperty(Building building)
        {
            var craftStation = new CraftingStation();
            craftStation.CraftableItems = CraftableItems;
            building.Properties.Add(Type, craftStation);
        }
    }
}
