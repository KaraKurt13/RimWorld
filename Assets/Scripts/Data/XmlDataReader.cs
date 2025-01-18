using Assets.Scripts.Objects;
using Assets.Scripts.Terrain;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using System.Xml;
using System.Xml.Serialization;
using UnityEngine;

public static class XmlDataReader
{
    private const string _dataPath = "Assets/Data/Data.xml";

    public static Dictionary<BuildingTypeEnum, BuildingType> InitObjectsData()
    {
        var objectTypes = new Dictionary<BuildingTypeEnum, BuildingType>();
        XmlDocument xmlDoc = new XmlDocument();
        xmlDoc.Load(_dataPath);
        XmlNodeList objects = xmlDoc.SelectNodes("Data/Things/ThingType");
        XmlSerializer ser = new XmlSerializer(typeof(BuildingType));


        foreach (XmlNode objectType in objects)
        {
            var reader = new XmlNodeReader(objectType);
            var obj = (BuildingType)ser.Deserialize(reader);
            if (obj.PropertyParameters != null)
            {
                var dict = (ExpandoObject)obj.PropertyParameters;
                foreach (var kvp in (IDictionary<string, object>)dict)
                {
                    Debug.Log($"Key: {kvp.Key}, Value: {kvp.Value}");
                }
            }
            obj.Prefab = Resources.Load<GameObject>("Prefabs/Things/" + obj.Name);
            objectTypes.Add(obj.Type, obj);
        }

        return objectTypes;
    }

    public static Dictionary<ItemTypeEnum, ItemType> InitItemsData()
    {
        var dict = new Dictionary<ItemTypeEnum, ItemType>();
        var xmlDoc = new XmlDocument();
        xmlDoc.Load(_dataPath);
        XmlNodeList itemsNodes = xmlDoc.SelectNodes("Data/Items/Item");
        XmlSerializer ser = new XmlSerializer(typeof(ItemType));

        foreach (XmlNode itemNode in itemsNodes)
        {
            var reader = new XmlNodeReader(itemNode);
            var item = (ItemType)ser.Deserialize(reader);
            var spritePath = itemNode.SelectSingleNode("SpritePath").InnerText;
            var sprite = Resources.Load<Sprite>(spritePath);
            item.Sprite = sprite;
            dict.Add(item.Type, item);
        }
        return dict;
    }

    public static Dictionary<BiomeTypeEnum, Biome> InitBiomesData()
    {
        var dict = new Dictionary<BiomeTypeEnum, Biome>();
        var xmlDoc = new XmlDocument();
        xmlDoc.Load(_dataPath);
        XmlNodeList biomeNodes = xmlDoc.SelectNodes("Data/Biomes/Biome");
        XmlSerializer ser = new XmlSerializer(typeof(Biome));

        foreach (XmlNode biomeNode in biomeNodes)
        {
            var reader = new XmlNodeReader(biomeNode);
            var biome = (Biome)ser.Deserialize(reader);
            dict.Add(biome.Type, biome);
        }
        return dict;
    }
}
