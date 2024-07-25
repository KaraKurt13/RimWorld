using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class GatherableResource : Property
    {
        public override PropertyTypeEnum Type => PropertyTypeEnum.GatherableResource;

        public List<ItemDrop> ItemDrops { get; private set; }

        public GatherableResource(ExpandoObject parameters, Thing thing) : base(parameters, thing)
        {
        }

        public void CompleteGathering()
        {

        }
    }
}