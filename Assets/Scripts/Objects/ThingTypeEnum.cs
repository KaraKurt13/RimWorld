using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ThingTypeEnum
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

    BigMetalGarbage,
    MetalGarbage,

    MetalWall,
    RockWall,
    BauxiteOre,
    IronOre,
    QuartzOre
}

public static class WallTypes
{
    public static readonly ThingTypeEnum[] All = new ThingTypeEnum[]
    {
        ThingTypeEnum.MetalWall,
        ThingTypeEnum.RockWall,
        ThingTypeEnum.BauxiteOre,
        ThingTypeEnum.IronOre,
        ThingTypeEnum.QuartzOre
    };
}

