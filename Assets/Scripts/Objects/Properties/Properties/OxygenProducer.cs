using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class OxygenProducer : Property
    {
        public override PropertyEnum Type => PropertyEnum.OxygenProducer;

        public override PropertyCategoryEnum Category => PropertyCategoryEnum.Device;

        public float ProduceValue { get; private set; }

        public OxygenProducer(ExpandoObject parameters, Thing thing) : base(parameters, thing)
        {
        }
    }
}