using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;

[XmlInclude(typeof(ItemsContainerPropertyType))]
public abstract class PropertyType
{
    public abstract PropertyTypeEnum Type { get; }

    public abstract void InitProperty(Building building);
}
