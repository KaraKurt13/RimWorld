using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class MineableResourcePropertyType : PropertyType
    {
        public override PropertyTypeEnum Type => PropertyTypeEnum.MineableResource;

        public int RequiredMiningLevel;// Temp

        public List<ItemDrop> ItemDrop { get; set; }

        public override void InitProperty(Thing thing)
        {
            thing.Property = new MineableResource(ItemDrop, RequiredMiningLevel);
        }
    }
}