using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class DroppedItem : Object, ISelectable
{
    public bool IsSelected { get; set; }

    public override string Name { get; }

    public override int Width => 1;

    public override int Height => 1;

    public override ObjectTypeEnum ObjectType => ObjectTypeEnum.DroppedItem;

    public ItemTypeEnum Type;

    public int Amount;

    public SpriteRenderer SpriteRenderer;

    public void PickUp(ItemsContainer container)
    {
        if (!container.ItemCanBeAdded(Type)) return;
        container.Add(Type, Amount);
        Destroy(gameObject);
    }
}
