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
        public OxygenProducerComponent OxygenProducerComponent;
        public HydroponicsComponent HydroponicsComponent;
        public BasicHeaterComponent BasicHeaterComponent;

        public void Init()
        {
            RadarComponent.InitRadarMap();
        }

        public void ComponentsUpdate()
        {
            if (Engine.Player.InteractedThing?.Property?.Category != PropertyCategoryEnum.Device)
            {
                HideAll();
                return;
            }
            var prop = Engine.Player.InteractedThing.Property as DeviceProperty;
            RadarComponent.ShowIf(prop.DeviceType == DeviceTypeEnum.Radar);
            OxygenProducerComponent.ShowIf(prop.Type == PropertyEnum.OxygenProducer);
            HydroponicsComponent.ShowIf(prop.Type == PropertyEnum.Hydroponics);
            BasicHeaterComponent.ShowIf(prop.Type == PropertyEnum.BasicHeatProducer);

            gameObject.SetActive(true);
        }

        public void HideAll()
        {
            gameObject.SetActive(false);
            RadarComponent.Hide();
            OxygenProducerComponent.Hide();
            HydroponicsComponent.Hide();
            BasicHeaterComponent.Hide();
        }
    }
}