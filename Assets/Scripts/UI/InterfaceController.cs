using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InterfaceController : MonoBehaviour
{
    public Engine Engine;

    public SelectionInterface SelectionInterface;

    public InventoryInterface InventoryInterface;

    public Transform DeviceInterfacesContainer;

    public UI_CraftingStation UI_CraftingStation;

    public void Init()
    {
        InventoryInterface.Init();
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
        DeviceInterfacesContainer.Find(type.ToString()).gameObject.SetActive(true);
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
        var craftingStation = (CraftingStation)building.Properties[PropertyTypeEnum.CraftingStation];
        UI_CraftingStation.DisplayCraftableStationInterface(craftingStation);
    }
}
