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

        public override int Width => 1;

        public override int Height => 1;

        public ItemTypeEnum ItemType;

        public int Amount;

        public SpriteRenderer SpriteRenderer;

        public void PickUp(ItemsContainer container)
        {
            if (!container.ItemCanBeAdded(ItemType, Amount)) return;
            container.Add(ItemType, Amount);
            Destroy();
        }

        public override void Destroy()
        {
            if (IsSelected) Engine.InterfaceController.SelectionInterface.SelectionBox.gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }
}