using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BuildingTypeEnum
{
    None,

    MainTerminal,
    Storage,
    MetalDoor,
    Radar,
    WeatherControl,
    Chair,
    Table,
    OxygenGenerator,
    CraftingStation,

    SmallBattery,
    SolarPanel,
    SmallHydroponics,
    MediumHydroponics,
    SmallHeater,

    BigMetalGarbage,
    MetalGarbage,

    MetalWall,
    AlienMetalWall,
    RockWall,
    BauxiteOre,
    IronOre,
    QuartzOre
}

public static class WallTypes
{
    public static readonly BuildingTypeEnum[] All = new BuildingTypeEnum[]
    {
        BuildingTypeEnum.MetalWall,
        BuildingTypeEnum.AlienMetalWall,
        BuildingTypeEnum.RockWall,
        BuildingTypeEnum.BauxiteOre,
        BuildingTypeEnum.IronOre,
        BuildingTypeEnum.QuartzOre
    };
}

