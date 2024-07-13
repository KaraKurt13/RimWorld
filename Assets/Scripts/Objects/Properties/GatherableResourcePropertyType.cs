using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class GatherableResourcePropertyType : PropertyType
    {
        public override PropertyTypeEnum Type => PropertyTypeEnum.GatherableResource;

        public List<ItemDrop> ItemDrop;

        public override void InitProperty(Thing thing)
        {
            var prop = new GatherableResource(ItemDrop);
            thing.Properties.Add(Type, prop);
        }
    }
}