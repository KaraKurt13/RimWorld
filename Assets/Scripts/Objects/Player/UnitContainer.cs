using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitContainer : IItemsContainer
{
    public Dictionary<ItemTypeEnum, int> Container { get; set; } = new();

    public int Size { get; set; }

    public UnitContainer(int size)
    {
        Size = size;
    }

    public void MoveItemToAnotherContainer(IItemsContainer container, ItemTypeEnum type)
    {
        if (!container.ItemCanBeAdded(type))
        {
            return;
        }

        var amount = Container[type];
        container.Add(type, amount);
        Remove(type, amount);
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
}
