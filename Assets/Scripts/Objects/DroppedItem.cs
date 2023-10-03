using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DroppedItem : Object, ISelectable
{
    public bool IsSelected { get; set; }

    public override string Name => throw new System.NotImplementedException();

    public override int Width => 1;

    public override int Height => 1;

    public Item Item;

    public int Amount;

    public void PickUp(ItemsContainer container)
    {

    }
}
