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
        }

        public void RemovePower(float value)
        {
            CurrentCharge -= value;
        }

        public PowerContainer(ExpandoObject parameters, Building building) : base(parameters, building)
        {
        }
    }
}