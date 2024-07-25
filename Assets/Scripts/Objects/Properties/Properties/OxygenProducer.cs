using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class OxygenProducer : Property
    {
        public override PropertyTypeEnum Type => PropertyTypeEnum.OxygenProducer;

        public float ProduceValue { get; private set; }

        public OxygenProducer(ExpandoObject parameters, Thing thing) : base(parameters, thing)
        {
        }
    }
}