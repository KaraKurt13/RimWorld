using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class DevicePropertyType : PropertyType
    {
        public override PropertyTypeEnum Type => PropertyTypeEnum.Device;

        public DeviceTypeEnum DeviceType;

        public override void InitProperty(Thing thing)
        {
            thing.Property = new DeviceProperty(DeviceType);
        }
    }
}