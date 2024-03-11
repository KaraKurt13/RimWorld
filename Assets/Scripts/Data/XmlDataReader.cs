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

    private static List<GathObject> _gath = new List<GathObject>();

    public static void InitData()
    {
        Dictionary<GatheringObjectTypeEnum, GathObject> gathObjects = new Dictionary<GatheringObjectTypeEnum, GathObject>();
        XmlDocument xmlDoc = new XmlDocument();
        xmlDoc.Load(_objectsPath);
        XmlNodeList gatheringObjects = xmlDoc.SelectNodes("GatheringObjects/GathObject");
        XmlSerializer ser = new XmlSerializer(typeof(GathObject));

        foreach (XmlNode gatheringObject in gatheringObjects)
        {
            var reader = new XmlNodeReader(gatheringObject);
            var obj = (GathObject)ser.Deserialize(reader);
            _gath.Add(obj);
            gathObjects.Add(obj.Type, obj);
        }
        Debug.Log(gathObjects.Count);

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
