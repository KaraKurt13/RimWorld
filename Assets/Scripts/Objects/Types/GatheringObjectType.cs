using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;

public class GatheringObjectType
{
    public GatheringObjectTypeEnum Type;

    [XmlIgnore]
    public GameObject Prefab;

    public string Name;

    public int Width;

    public int Height;

    public List<ItemDrop> Drop;
}

