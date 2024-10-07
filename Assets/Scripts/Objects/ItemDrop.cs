using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Progress;

public class ItemDrop
{
    public ItemTypeEnum Type;

    public int MinAmount, MaxAmount;

    public float DropChance;

    public KeyValuePair<ItemTypeEnum, int> GetItemDrop()
    {
        var dropped = MathHelper.TryChance(DropChance);

        if (!dropped) return new KeyValuePair<ItemTypeEnum, int>(Type, 0);

        var amount = Random.Range(MinAmount, MaxAmount + 1);
        return new KeyValuePair<ItemTypeEnum, int>(Type, amount);
    }
}
