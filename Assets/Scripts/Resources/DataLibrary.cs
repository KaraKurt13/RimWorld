using Assets.Scripts.Terrain;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class DataLibrary
{
    public static TileSprites TileSprites;

    public static StructurePrefabs StructurePrefabs;

    public static BuildingPrefabs BuildingPrefabs;

    public static Dictionary<GatheringObjectTypeEnum, GatheringObjectType> GatheringTypes;

    public static Dictionary<ItemTypeEnum, Item> Items = new Dictionary<ItemTypeEnum, Item>();

    public static Dictionary<BiomeTypeEnum, Biome> Biomes = new Dictionary<BiomeTypeEnum, Biome>();

    public static BiomeResources BiomeResources;

    public static GameObject DroppedItemPrefab;

    public static void Init()
    {
        TileSprites = new TileSprites();
        Items = XmlDataReader.InitItemsData();
        GatheringTypes = XmlDataReader.InitData();
        Biomes = XmlDataReader.InitBiomesData();
        BiomeResources.Init();
    }
}
