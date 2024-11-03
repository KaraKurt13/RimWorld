using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class BasicHeatProducer : DeviceProperty, IPowerDevice, IPowerConsumer, IPowerControllable, IHeatProducer
    {
        #region GameData
        public int MinHeatGeneration { get; set; }

        public int MaxHeatGeneration { get; set; }

        public int BasicHeatProducing { get; set; } = 0;

        public float PowerPerHeatUnit { get; set; }

        #endregion GameData

        public int SetGeneration { get; set; }

        public int CurrentGeneration
        {
            get
            {
                if (!IsOn || !IsPowered) return 0;
                return SetGeneration;
            }
        }
        

        public override PropertyEnum Type => PropertyEnum.BasicHeatProducer;

        public override PropertyCategoryEnum Category => PropertyCategoryEnum.Device;

        public float RequiredPower
        {
            get
            {
                return Mathf.Abs(CurrentGeneration) * PowerPerHeatUnit; 
            }

            set
            {
                return;
            }
        }
        public bool IsPowered { get; set; } = true;

        public bool IsOn { get; set; }

        public BasicHeatProducer(ExpandoObject parameters, Thing thing) : base(parameters, thing)
        {

        }
    }
}