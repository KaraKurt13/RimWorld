using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Serialization;
using UnityEngine;

public class ItemsPrefabs
{
    public Dictionary<ItemTypeEnum, Item> Prefabs = new Dictionary<ItemTypeEnum, Item>();

    public ItemsPrefabs()
    {
        XmlDataReader.InitItemsData(Prefabs);
        XmlDataReader.InitData();
    }
}
