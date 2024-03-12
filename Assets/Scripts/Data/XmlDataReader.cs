 using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Serialization;
using UnityEngine;

public static class XmlDataReader
{
    private const string _objectsPath = "Assets/Data/Data.xml";
    private const string _itemsPath = "Assets/Data/Items.xml";

    private static dynamic _currentData;

    public static Dictionary<GatheringObjectTypeEnum, GatheringObjectType> InitData()
    {
        var gathObjects = new Dictionary<GatheringObjectTypeEnum, GatheringObjectType>();
        XmlDocument xmlDoc = new XmlDocument();
        xmlDoc.Load(_objectsPath);
        XmlNodeList gatheringObjects = xmlDoc.SelectNodes("GatheringObjects/GatheringObjectType");
        XmlSerializer ser = new XmlSerializer(typeof(GatheringObjectType));

        foreach (XmlNode gatheringObject in gatheringObjects)
        {
            var reader = new XmlNodeReader(gatheringObject);
            var obj = (GatheringObjectType)ser.Deserialize(reader);
            var prefabPath = gatheringObject.SelectSingleNode("PrefabPath").InnerText;
            var prefab = UnityEngine.Resources.Load<GameObject>(prefabPath);
            obj.Prefab = prefab;
            gathObjects.Add(obj.Type, obj);
        }

        return gathObjects;
    }

    public static void InitItemsData(Dictionary<ItemTypeEnum, Item> dict)
    {
        var xmlDoc = new XmlDocument();
        xmlDoc.Load(_itemsPath);
        XmlNodeList itemsNodes = xmlDoc.SelectNodes("Items/Item");
        XmlSerializer ser = new XmlSerializer(typeof(Item));

        foreach (XmlNode itemNode in itemsNodes)
        {
            var reader = new XmlNodeReader(itemNode);
            var item = (Item)ser.Deserialize(reader);
            var spritePath = itemNode.SelectSingleNode("SpritePath").InnerText;
            var sprite = UnityEngine.Resources.Load<Sprite>(spritePath);
            item.Sprite = sprite;
            dict.Add(item.Type, item);
        }
    }

}
