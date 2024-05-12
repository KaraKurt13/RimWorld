using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;

public class BuildingType
{
    [XmlIgnore]
    public GameObject Prefab;

    public string Name;

    public string Description;

    public bool IsVisionObstacle = false;

    public bool IsRoomBoundary;

    public BuildingTypeEnum Type;

    public BuildingInteractionTypeEnum InteractionType;

    public List<string> AltStateNames;

    public PropertyType Property;

    public float Durability;

    public int Width;

    public int Height;
}
