using Assets.Scripts.Objects;
using Assets.Scripts.Terrain;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Serialization;
using UnityEngine;

public static class XmlDataReader
{
    private const string _dataPath = "Assets/Data/Data.xml";

    /*public static Dictionary<GatheringObjectTypeEnum, GatheringObjectType> InitData()
    {
        var gathObjects = new Dictionary<GatheringObjectTypeEnum, GatheringObjectType>();
        XmlDocument xmlDoc = new XmlDocument();
        xmlDoc.Load(_dataPath);
        XmlNodeList gatheringObjects = xmlDoc.SelectNodes("Data/GatheringObjects/GatheringObjectType");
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
    }*/

    public static Dictionary<ThingTypeEnum, ThingType> InitObjectsData()
    {
        var objectTypes = new Dictionary<ThingTypeEnum, ThingType>();
        XmlDocument xmlDoc = new XmlDocument();
        xmlDoc.Load(_dataPath);
        XmlNodeList objects = xmlDoc.SelectNodes("Data/Things/ThingType");
        XmlSerializer ser = new XmlSerializer(typeof(ThingType));

        foreach (XmlNode objectType in objects)
        {
            var reader = new XmlNodeReader(objectType);
            var obj = (ThingType)ser.Deserialize(reader);
            obj.Prefab = Resources.Load<GameObject>("Prefabs/Things/" + obj.Name);
            objectTypes.Add(obj.Type, obj);
        }

        return objectTypes;
    }

    /*public static Dictionary<ThingTypeEnum, BuildingType> InitBuildingTypes()
    {
        var buildingTypes = new Dictionary<ThingTypeEnum, BuildingType>();
        XmlDocument xmlDoc = new XmlDocument();
        xmlDoc.Load(_dataPath);
        XmlNodeList buildings = xmlDoc.SelectNodes("Data/Buildings/BuildingType");
        XmlSerializer ser = new XmlSerializer(typeof(BuildingType));

        foreach (XmlNode buildingType in buildings)
        {
            var reader = new XmlNodeReader(buildingType);
            var building = (BuildingType)ser.Deserialize(reader);
            building.Prefab = Resources.Load<GameObject>("Prefabs/Building/" + building.Name);
            buildingTypes.Add(building.Type, building);
        }

        return buildingTypes;
    }*/

    public static Dictionary<ItemTypeEnum, Item> InitItemsData()
    {
        var dict = new Dictionary<ItemTypeEnum, Item>();
        var xmlDoc = new XmlDocument();
        xmlDoc.Load(_dataPath);
        XmlNodeList itemsNodes = xmlDoc.SelectNodes("Data/Items/Item");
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
