using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class OxygenProducer : Property
    {
        public override PropertyTypeEnum Type => PropertyTypeEnum.OxygenProducer;

        public float ProduceValue;

        public OxygenProducer(float produceValue)
        {
            ProduceValue = produceValue;
        }
    }
}