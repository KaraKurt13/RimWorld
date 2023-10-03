using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Resources : MonoBehaviour
{
    public TileSprites TileSprites;

    public StructurePrefabs StructurePrefabs;

    public BuildingPrefabs BuildingPrefabs;

    public BiomeResources BiomeResources;

    public ItemsPrefabs ItemsPrefabs;

    private void Start()
    {
        ItemsPrefabs = new ItemsPrefabs();
    }
}
