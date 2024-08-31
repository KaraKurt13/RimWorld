using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class OxygenProducer : DeviceProperty, IPowerDevice, IPowerConsumer, IPowerControllable
    {
        public override PropertyEnum Type => PropertyEnum.OxygenProducer;

        public float MaxProduceValue { get; private set; }

        public float CurrentProduceValue { get; set; } = 0;

        public float RequiredPower { get; set; }

        public bool IsPowered { get; set; } = false;

        public bool IsOn { get; set; }

        public OxygenProducer(ExpandoObject parameters, Thing thing) : base(parameters, thing)
        {
        }
    }
}