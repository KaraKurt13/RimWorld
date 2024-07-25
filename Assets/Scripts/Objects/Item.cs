using Assets.Scripts.Craft;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item
{
    public string Name;

    public ItemTypeEnum Type;

    public ItemRarity Rarity;

    public string Description;

    public Sprite Sprite;

    public string SpritePath;

    public bool IsStackable;

    public CraftRecipe CraftRecipe;
}
