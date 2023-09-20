using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "Structures")]
public class StructurePrefab : ScriptableObject
{
    public string Name;

    public StructureTilemap StructureTilemap;

    public StructureTypeEnum Type;
}
