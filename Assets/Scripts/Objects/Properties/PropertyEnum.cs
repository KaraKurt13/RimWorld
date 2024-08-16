using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public enum PropertyEnum
    {
        None,
        ItemsContainer,
        DeviceProperty,
        CraftingStation,
        Wall,
        SimpleDoor,
        OxygenProducer,
        MineableResource,
        GatherableResource,
        
        SimpleTerminal,
        MainTerminal,
    }

    public static class PropertyParameters
    {
        public static readonly Dictionary<PropertyEnum, Type> PropertiesContent = new()
        {
            { PropertyEnum.ItemsContainer, typeof(ItemsContainerContentData) },
            { PropertyEnum.Terminal, typeof(MessageContentData) }
        };
    }
}