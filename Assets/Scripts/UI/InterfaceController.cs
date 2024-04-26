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

    public void DisplayDeviceInterface(Building building)
    {
        var type = building.BuildingType.Type;
        switch (type)
        {
            case BuildingTypeEnum.MainTerminal:
                DisplayMainTerminal();
                break;
            case BuildingTypeEnum.Radar:
                DisplayRadar();
                break;
            case BuildingTypeEnum.WeatherControl:
                DisplayWeatherControl();
                break;
            case BuildingTypeEnum.OxygenGenerator:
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

    public void DisplayCraftingStation(Building building)
    {
        var craftingStation = (CraftingStation)building.Properties[PropertyTypeEnum.CraftingStation];
        UI_CraftingStation.DisplayCraftableStationInterface(craftingStation);
    }
}
