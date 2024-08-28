using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class PowerContainer : Property, IPowerDevice
    {
        public float MaxCapacity { get; set; }

        public float CurrentCharge { get; set; } = 0;

        public override PropertyEnum Type => PropertyEnum.PowerContainer;

        public override PropertyCategoryEnum Category => PropertyCategoryEnum.None;

        public bool IsFull()
        {
            return CurrentCharge == MaxCapacity;
        }

        public void AddPower(float value)
        {
            CurrentCharge += value;
            Debug.Log($"current capacity of battery {CurrentCharge}");
        }

        public void RemovePower(float value)
        {
            CurrentCharge -= value;
            Debug.Log($"current capacity of battery {CurrentCharge}");
        }

        public PowerContainer(ExpandoObject parameters, Thing thing) : base(parameters, thing)
        {
        }
    }
}