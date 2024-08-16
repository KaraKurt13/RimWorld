using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitContainer
{
    public Dictionary<ItemTypeEnum, int> Container = new();

    public int Size;

    public UnitContainer(int size)
    {
        Size = size;
    }

    public void Add(ItemTypeEnum item, int amount)
    {
        if (Container.ContainsKey(item))
        {
            Container[item] += amount;
            return;
        }
        Container.Add(item, amount);
    }

    public void Remove(ItemTypeEnum item, int amount)
    {
        Container[item] -= amount;
        if (Container[item] == 0) Container.Remove(item);
    }

    public bool ItemCanBeAdded(ItemTypeEnum item)
    {
        if (Container.ContainsKey(item) || Container.Count < Size)
        {
            return true;
        }
        return false;
    }

    public void TakeItemFromContainer(SimpleItemsContainer playerInventory, ItemTypeEnum type)
    {
        if (!playerInventory.ItemCanBeAdded(type))
        {
            return;
        }

        var amount = Container[type];
        playerInventory.Add(type, amount);
        Remove(type, amount);
    }
}
