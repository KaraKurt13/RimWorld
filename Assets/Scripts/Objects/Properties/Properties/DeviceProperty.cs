using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class DeviceProperty : Property
    {
        public override PropertyTypeEnum Type => PropertyTypeEnum.DeviceProperty;

        public DeviceTypeEnum DeviceType { get; private set; }

        public DeviceProperty(ExpandoObject parameters, Thing thing) : base(parameters, thing)
        {

        }
    }
}