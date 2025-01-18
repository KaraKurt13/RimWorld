using Assets.Scripts.Craft;
using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Infrastructure;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects
{
    public class ItemType : IThingType
    {
        #region General
        public string Name { get; set; }

        public string Description { get; set; }

        public Sprite Sprite { get; set; }

        public bool IsDestructible { get; set; }

        public bool IsObstacle { get; set; }

        public bool IsRotatable { get; set; }

        public float MaxDurability { get; set; }
        #endregion General

        public ItemTypeEnum Type { get; set; }

        public ItemCategoryTypeEnum Category { get; set; }

        public ItemRarity Rarity { get; set; }

        public ItemUsageBase Usage { get; set; }

        public string SpritePath { get; set; }

        public int MaxStackCount { get; set; }

        public bool IsStackable { get; set; }

        public CraftRecipe CraftRecipe { get; set; }
    }
}