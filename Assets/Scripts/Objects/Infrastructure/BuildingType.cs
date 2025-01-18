using Assets.Scripts.Craft;
using Assets.Scripts.Objects.Infrastructure;
using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using System.Xml.Serialization;
using UnityEngine;

namespace Assets.Scripts.Objects
{
    public class BuildingType : IThingType
    {
        #region GameData
        public string Name { get; set; }

        public string Description { get; set; }

        public bool IsVisionObstacle { get; set; } = false;

        public bool IsRoomBoundary { get; set; } = false;

        public bool IsDestructible { get; set; } = true;

        public bool IsObstacle { get; set; } = true;

        public bool IsRotatable { get; set; } = false;

        public bool CanBeConstructed { get; set; } = true;

        public List<ItemRequirement> ConstructionRecipe { get; set; } = new();

        public BuildingTypeEnum Type { get; set; }

        public ThingCategoryEnum ThingCategory { get; set; }

        public bool AutorotationRequired { get; set; } = false;

        public List<string> AltStateNames { get; set; } = new();

        public PropertyEnum PropertyType { get; set; }

        public dynamic PropertyParameters { get; set; }

        public float Durability { get; set; }

        public int Width { get; set; }

        public int Height { get; set; }

        public Sprite Sprite { get; set; }

        public float MaxDurability { get; set; }
        #endregion GameData

        public GameObject Prefab;

        public Sprite Sprite_N, Sprite_W, Sprite_S;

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