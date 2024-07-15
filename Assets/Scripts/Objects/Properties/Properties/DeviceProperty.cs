using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class DeviceProperty : Property
    {
        public override PropertyTypeEnum Type => PropertyTypeEnum.Device;

        public DeviceTypeEnum DeviceType { get; private set; }

        public DeviceProperty(DeviceTypeEnum deviceType) 
        { 
            DeviceType = deviceType;
        }
    }
}