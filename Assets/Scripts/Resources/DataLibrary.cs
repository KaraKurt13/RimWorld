using Assets.Scripts.Terrain;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataLibrary : MonoBehaviour
{
    public TileSprites TileSprites;

    public StructurePrefabs StructurePrefabs;

    public BuildingPrefabs BuildingPrefabs;

    public Dictionary<GatheringObjectTypeEnum, GatheringObjectType> GatheringTypes;

    public Dictionary<ItemTypeEnum, Item> Items = new Dictionary<ItemTypeEnum, Item>();

    public Dictionary<BiomeTypeEnum, Biome> Biomes = new Dictionary<BiomeTypeEnum, Biome>();

    public BiomeResources BiomeResources;

    public GameObject DroppedItemPrefab;

    public void Init()
    {
        TileSprites = new TileSprites();
        Items = XmlDataReader.InitItemsData();
        GatheringTypes = XmlDataReader.InitData();
        Biomes = XmlDataReader.InitBiomesData();
        BiomeResources.Init();
    }

    private void InitSprites()
    {

    }
}
