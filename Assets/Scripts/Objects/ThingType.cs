using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;

namespace Assets.Scripts.Objects
{
    public class ThingType
    {
        [XmlIgnore]
        public GameObject Prefab;

        public string Name;

        public string Description;

        public bool IsVisionObstacle = false;

        public bool IsRoomBoundary;

        public ThingTypeEnum Type;

        public BuildingInteractionTypeEnum InteractionType;

        public List<string> AltStateNames;

        public PropertyType Property;

        public float Durability;

        public int Width;

        public int Height;
    }
}