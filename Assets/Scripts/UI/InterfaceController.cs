using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InterfaceController : MonoBehaviour
{
    public Engine Engine;

    public SelectionInterface SelectionInterface;

    public InventoryInterface InventoryInterface;

    public Transform DeviceInterfacesContainer;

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
}
