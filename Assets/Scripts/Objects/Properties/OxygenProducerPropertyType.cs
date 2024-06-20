using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class OxygenProducerPropertyType : PropertyType
    {
        public override PropertyTypeEnum Type => PropertyTypeEnum.OxygenProducer;

        public float ProduceValue;

        public override void InitProperty(Building building)
        {
            var producer = new OxygenProducer(ProduceValue);
            building.Properties.Add(PropertyTypeEnum.OxygenProducer, producer);
        }
    }
}