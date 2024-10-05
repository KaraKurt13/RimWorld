using Assets.Scripts.Craft;
using Assets.Scripts.Objects;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects
{
    public class ItemType
    {
        public string Name { get; set; }

        public ItemTypeEnum Type { get; set; }

        public ItemCategoryTypeEnum Category { get; set; }

        public ItemRarity Rarity { get; set; }

        public ItemUsageBase Usage { get; set; }

        public string Description { get; set; }

        public Sprite Sprite;

        public string SpritePath { get; set; }

        public int MaxStackCount { get; set; }

        public bool IsStackable { get; set; }

        public CraftRecipe CraftRecipe { get; set; }
    }
}