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
            if (Engine.Player.InteractedThing?.Property?.Type != PropertyTypeEnum.DeviceProperty)
            {
                HideAll();
                return;
            }
            var prop = Engine.Player.InteractedThing.Property as DeviceProperty;
            gameObject.SetActive(true);
            RadarComponent.ShowIf(prop.DeviceType == DeviceTypeEnum.Radar);
        }

        public void HideAll()
        {
            gameObject.SetActive(false);
            RadarComponent.Hide();
        }
    }
}