using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemsContainer
{
    public Dictionary<ItemTypeEnum, int> Container = new Dictionary<ItemTypeEnum, int>();

    public int Size;

    public ItemsContainer(int size)
    {
        Size = size;
    }

    public void Add(ItemTypeEnum item, int amount)
    {
        if(Container.ContainsKey(item))
        {
            Container[item] += amount;
            Debug.Log(Container[item]);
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
        if(Container.ContainsKey(item) || Container.Count < Size)
        {
            return true;
        }
        Debug.Log(false);
        return false;
    }
}
