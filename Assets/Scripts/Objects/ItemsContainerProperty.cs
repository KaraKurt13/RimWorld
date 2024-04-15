using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;

public class ItemsContainerProperty : PropertyType
{
    public override PropertyTypeEnum Type => PropertyTypeEnum.ItemsContainer;

    public int Size;

    public override void InitProperty(Building building)
    {
        building.Container = new ItemsContainer(Size);
    }
}
