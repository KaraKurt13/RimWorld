using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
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

        public bool IsDestructible = true;

        public ThingTypeEnum Type;

        public ThingCategoryEnum ThingCategory;

        public List<string> AltStateNames = new();

        public PropertyEnum PropertyType;

        public dynamic PropertyParameters { get; set; }

        public float Durability;

        public int Width;

        public int Height;
    }
}