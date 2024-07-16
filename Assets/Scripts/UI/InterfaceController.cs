using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Properties;
using Assets.Scripts.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.UI
{
    public class InterfaceController : MonoBehaviour
    {
        public Engine Engine;

        public SelectionInterface SelectionInterface;

        public DeviceComponentsController DeviceComponentsController;
        public PlayerInventoryComponent PlayerInventoryComponent;

        public InventoryInterface InventoryInterface;

        public UI_CraftingStation UI_CraftingStation;

        public ActionBarComponent ActionBarComponent;

        public RadarComponent RadarComponent;

        public void NotifyChange()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                PlayerInventoryComponent.Hide();
                DeviceComponentsController.HideAll();
                return;
            }
            ActionBarComponent.ShowIf(Engine.Player.CurrentAction != ActionTypeEnum.None);
            PlayerInventoryComponent.ShowIf(Input.GetKeyDown(KeyCode.I)
                || Engine.Player.InteractedThing?.Property?.Type == PropertyTypeEnum.ItemsContainer); ;
            DeviceComponentsController.ComponentsUpdate();

        }

        public void Init()
        {
            //InventoryInterface.Init();
            DeviceComponentsController.Init();
            PlayerInventoryComponent.Init();
        }

        public void DisplayDeviceInterface(Thing building)
        {
            var type = building.Type;
            switch (type.Type)
            {
                case ThingTypeEnum.MainTerminal:
                    DisplayMainTerminal();
                    break;
                case ThingTypeEnum.Radar:
                    DisplayRadar();
                    break;
                case ThingTypeEnum.WeatherControl:
                    DisplayWeatherControl();
                    break;
                case ThingTypeEnum.OxygenGenerator:
                    DisplayOxygenGenerator();
                    break;
            }
        }

        private void DisplayMainTerminal() // add properties
        {

        }

        private void DisplayRadar()
        {

        }

        private void DisplayWeatherControl()
        {

        }

        private void DisplayOxygenGenerator()
        {

        }

        public void DisplayCraftingStation(Thing building)
        {
            var craftingStation = (CraftingStation)building.Property;
            UI_CraftingStation.DisplayCraftableStationInterface(craftingStation);
        }
    }
}