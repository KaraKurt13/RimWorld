using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class GatherableResource : Property
    {
        public override PropertyEnum Type => PropertyEnum.GatherableResource;

        public List<ItemDrop> ItemDrops { get; private set; }

        public override PropertyCategoryEnum Category => PropertyCategoryEnum.Resource;

        public GatherableResource(ExpandoObject parameters, Thing thing) : base(parameters, thing)
        {
        }

        public void CompleteGathering()
        {

        }
    }
}