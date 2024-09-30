using Assets.Scripts.Craft;
using Assets.Scripts.Objects;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemType
{
    public string Name;

    public ItemTypeEnum Type;

    public ItemRarity Rarity;

    public ItemUsageBase Usage;

    public string Description;

    public Sprite Sprite;

    public string SpritePath;

    public int MaxStackCount;

    public bool IsStackable;

    public CraftRecipe CraftRecipe;
}
