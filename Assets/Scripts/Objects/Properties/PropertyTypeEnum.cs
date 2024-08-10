using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public enum PropertyTypeEnum
    {
        None,
        ItemsContainer,
        DeviceProperty,
        CraftingStation,
        Wall,
        Door,
        OxygenProducer,
        MineableResource,
        GatherableResource,
        Terminal
    }

    public static class PropertyParameters
    {
        public static readonly Dictionary<PropertyTypeEnum, Type> PropertiesContent = new()
        {
            { PropertyTypeEnum.ItemsContainer, typeof(ItemsContainerContentData) },
            { PropertyTypeEnum.Terminal, typeof(MessageContentData) }
        };
    }
}