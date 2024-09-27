using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Assets.Scripts.Objects
{
    public class DroppedItem : Thing, ISelectable
    {
        public override ThingCategoryEnum ThingCategory => ThingCategoryEnum.DroppedItem;

        public ItemTypeEnum ItemType;

        public int Amount;

        public SpriteRenderer SpriteRenderer;

        public void PickUp(ItemsContainer container)
        {
            if (!container.ItemCanBeAdded(ItemType)) return;
            container.Add(ItemType, Amount);
            Destroy(gameObject);
        }
    }
}