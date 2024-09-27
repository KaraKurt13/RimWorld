using Assets.Scripts.Craft;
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
        public GameObject Prefab;

        public string Name;

        public string Description;

        public bool IsVisionObstacle = false;

        public bool IsRoomBoundary = false;

        public bool IsDestructible = true;

        public bool IsObstacle = true;

        public bool IsRotatable = false;

        public bool CanBeConstructed = true;

        public List<ItemRequirement> ConstructionRecipe = new();

        public Sprite Sprite, Sprite_N, Sprite_W, Sprite_S;

        // Used for thing like doors
        public bool AutorotationRequired = false;

        public ThingTypeEnum Type;

        public ThingCategoryEnum ThingCategory;

        public List<string> AltStateNames = new();

        public PropertyEnum PropertyType;

        public dynamic PropertyParameters { get; set; }

        public float Durability;

        public int Width;

        public int Height;

        public Sprite GetSprite(ThingOrientation orientation = ThingOrientation.E)
        {
            if (!IsRotatable) return Sprite;

            switch (orientation)
            {
                case ThingOrientation.E:
                    return Sprite;
                case ThingOrientation.N:
                    return Sprite_N;
                case ThingOrientation.W:
                    return Sprite_W;
                case ThingOrientation.S:
                    return Sprite_S;
            }
            return null;
        }
    }
}