using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects
{
    public class ItemsContainer
    {
        public Dictionary<ItemTypeEnum, int> Container { get; set; } = new();

        public int Size { get; }

        public ItemsContainer(int size)
        {
            Size = size;
        }

        public void MoveItemToAnotherContainer(ItemsContainer container, ItemTypeEnum type)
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

        public bool HasItem(ItemTypeEnum item, int amount = 1)
        {
            if (!Container.TryGetValue(item, out var value))
            {
                return false;
            }

            return value >= amount;
        }
    }
}