using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.UI
{
    public class DeviceComponentsController : MonoBehaviour
    {
        public Engine Engine;

        public RadarComponent RadarComponent;

        public void Init()
        {
            RadarComponent.InitRadarMap();
        }

        public void ComponentsUpdate()
        {
            var prop = (DeviceProperty)Engine.Player.InteractedThing.Property;
            RadarComponent.ShowIf(prop.DeviceType == DeviceTypeEnum.Radar);
        }

        public void HideAll()
        {
            RadarComponent.Hide();
        }
    }
}