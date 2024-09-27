using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;

public interface IItemsContainer
{
    public Dictionary<ItemTypeEnum, int> Container { get; set; }

    public int Size { get; set; }

    public abstract void Add(ItemTypeEnum item, int amount);

    public void Remove(ItemTypeEnum item, int amount);

    public bool ItemCanBeAdded(ItemTypeEnum item);

    public void MoveItemToAnotherContainer(IItemsContainer container, ItemTypeEnum type);
}
