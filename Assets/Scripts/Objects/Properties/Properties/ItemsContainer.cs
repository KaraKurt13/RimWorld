using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class ItemsContainer : Property
    {
        public Dictionary<ItemTypeEnum, int> Container = new();

        public int Size;

        public string Name;

        public override PropertyTypeEnum Type => PropertyTypeEnum.ItemsContainer;

        public ItemsContainer(int size, string name)
        {
            Size = size;
            Name = name;
            Add(ItemTypeEnum.Stone, 1);
            Add(ItemTypeEnum.Metal, 2);
            Add(ItemTypeEnum.BasicComponent, 3);
        }

        public void Add(ItemTypeEnum item, int amount)
        {
            if (Container.ContainsKey(item))
            {
                Container[item] += amount;
                EventManager.UIEvent.StorageChanged?.Invoke();
                return;
            }
            Container.Add(item, amount);
            EventManager.UIEvent.StorageChanged?.Invoke();
        }

        public void Remove(ItemTypeEnum item, int amount)
        {
            Container[item] -= amount;
            if (Container[item] == 0) Container.Remove(item);
            EventManager.UIEvent.StorageChanged?.Invoke();
        }

        public bool ItemCanBeAdded(ItemTypeEnum item)
        {
            if (Container.ContainsKey(item) || Container.Count < Size)
            {
                return true;
            }
            return false;
        }

        public void TakeItemFromContainer(ItemsContainer playerInventory, ItemTypeEnum type)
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
}
