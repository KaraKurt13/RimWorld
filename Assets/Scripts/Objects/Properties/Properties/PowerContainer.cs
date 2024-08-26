using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public abstract class PowerContainer : Property, IPowerDevice
    {
        public float MaxCapacity { get; }

        public float CurrentCharge { get; set; }

        public bool IsFull()
        {
            return CurrentCharge == MaxCapacity;
        }

        public void AddPower(float value)
        {

        }

        public void RemovePower(float value)
        {

        }

        public PowerContainer(ExpandoObject parameters, Thing thing) : base(parameters, thing)
        {
        }
    }
}