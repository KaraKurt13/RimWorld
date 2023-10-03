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
        InitItems();
    }

    public void InitItems()
    {
        var xmlDoc = new XmlDocument();
        xmlDoc.Load("Assets/Data/Items.xml");
        XmlNodeList itemsNodes = xmlDoc.SelectNodes("Items/Item");
        XmlSerializer ser = new XmlSerializer(typeof(Item));

        foreach (XmlNode itemNode in itemsNodes)
        {
            var reader = new XmlNodeReader(itemNode);
            var item = (Item)ser.Deserialize(reader);
            var spritePath = itemNode.SelectSingleNode("SpritePath").InnerText;
            var sprite = UnityEngine.Resources.Load<Sprite>(spritePath);
            item.Sprite = sprite;
            Prefabs.Add(item.Type, item);
        }
    }
}
