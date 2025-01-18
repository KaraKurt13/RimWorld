using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Infrastructure;
using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Assets.Scripts.Objects
{
    public class DroppedItem : TypedThing<ItemType>
    {
        public override ThingCategoryEnum ThingCategory => ThingCategoryEnum.DroppedItem;

        public ItemTypeEnum ItemType;

        public int Amount;

        private void Start()
        {
            Width = 1;
            Height = 1;
        }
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