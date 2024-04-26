using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    [XmlInclude(typeof(ItemsContainerPropertyType))]
    [XmlInclude(typeof(CraftingStationPropertyType))]
    public abstract class PropertyType
    {
        public abstract PropertyTypeEnum Type { get; }

        public abstract void InitProperty(Building building);
    }
}