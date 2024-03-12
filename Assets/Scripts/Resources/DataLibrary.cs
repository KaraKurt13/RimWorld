using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataLibrary : MonoBehaviour
{
    public TileSprites TileSprites;

    public StructurePrefabs StructurePrefabs;

    public BuildingPrefabs BuildingPrefabs;

    public Dictionary<GatheringObjectTypeEnum, GatheringObjectType> GatheringTypes;

    public GatheringObjectPrefabs GatheringObjectPrefabs;

    public BiomeResources BiomeResources;

    public ItemsPrefabs ItemsPrefabs;

    public GameObject DroppedItemPrefab;

    public void Init()
    {
        ItemsPrefabs = new ItemsPrefabs();
        GatheringTypes = XmlDataReader.InitData();
        BiomeResources.Init();
    }
}
