using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class GatherableResource : Property
    {
        public override PropertyTypeEnum Type => PropertyTypeEnum.GatherableResource;

        public List<ItemDrop> ItemDrop;

        public GatherableResource(List<ItemDrop> itemDrops)
        {
            ItemDrop = itemDrops;
        }

        public void CompleteGathering()
        {

        }
    }
}