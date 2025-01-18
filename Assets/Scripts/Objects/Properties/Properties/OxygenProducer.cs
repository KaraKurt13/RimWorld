using Assets.Scripts.Helpers;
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

        public float SetProduceValue { get; set; }

        public float CurrentProduceValue 
        { 
            get
            {
                if (!IsOn) return 0;
                return SetProduceValue;
            }
        }

        private float _requiredPower;
        public float RequiredPower 
        {
            get
            {
                return _requiredPower * (CurrentProduceValue / MaxProduceValue);
            }
            set
            {
                _requiredPower = value;
            }
        }

        public bool IsPowered { get; set; } = false;

        public bool IsOn { get; set; }

        public OxygenProducer(ExpandoObject parameters, Thing thing) : base(parameters, thing)
        {
        }

        public override void Init()
        {
            Find.Engine.OxygenSystem.OxygenProducers.Add(RelatedThing);
        }

        public override void OnDestroy()
        {
            Find.Engine.OxygenSystem.OxygenProducers.Remove(RelatedThing);
        }
    }
}