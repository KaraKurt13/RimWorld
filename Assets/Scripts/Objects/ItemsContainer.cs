using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.Objects
{
    public class ItemsContainer
    {
        public Dictionary<ItemTypeEnum, List<ItemThing>> Container { get; set; } = new();

        public int Size { get; }

        public ItemsContainer(int size)
        {
            Size = size;
        }

        public void MoveItemToAnotherContainer(ItemsContainer container, ItemThing item)
        {
            var amount = item.StackCount;
            if (!container.ItemCanBeAdded(item.Type.Type, amount))
            {
                return;
            }

            container.Add(item);
            Remove(item);
        }

        public void Add(ItemTypeEnum item, int amount)
        {
            if (!Container.ContainsKey(item)) Container[item] = new();

            var stacks = Container[item];
            var maxStackCount = DataLibrary.Items[item].MaxStackCount;

            foreach (var stack in stacks)
            {
                if (stack.StackCount < maxStackCount)
                {
                    var canAdd = maxStackCount - stack.StackCount;
                    var toAdd = Mathf.Min(amount, canAdd);

                    stack.StackCount += toAdd;
                    amount -= toAdd;

                    if (amount <= 0) return;
                }
            }

            while (amount > 0)
            {
                int stackToAdd = Mathf.Min(amount, maxStackCount);
                amount -= stackToAdd;
                stacks.Add(new ItemThing(item) { StackCount = stackToAdd });
            }
        }

        public void Add(ItemThing item)
        {
            var itemType = item.Type.Type;
            if (Container.ContainsKey(itemType)) 
            {
                Container[itemType].Add(item);
                return;
            }
            Container.Add(itemType, new List<ItemThing>() { item });
        }

        public void Remove(ItemTypeEnum item, int amount)
        {
            var items = Container[item].OrderBy(i => i.StackCount);
            foreach (var itemStack in items)
            {
                if (amount <= 0) break;
                if (itemStack.StackCount <= amount)
                {
                    amount -= itemStack.StackCount;
                    Container[item].Remove(itemStack);
                }
                else
                {
                    itemStack.StackCount -= amount;
                    amount = 0;
                }
            }

            if (!Container[item].Any()) Container.Remove(item);
        }

        public void Remove(ItemThing item)
        {
            var itemType = item.Type.Type;
            Container[itemType].Remove(item);
            if (!Container[itemType].Any()) Container.Remove(itemType);
        }

        public bool ItemCanBeAdded(ItemTypeEnum item, int amount)
        {
            var maxStackCount = DataLibrary.Items[item].MaxStackCount;
            if (Container.ContainsKey(item))
            {
                var availableSpace = Container[item].Sum(i => maxStackCount - i.StackCount);
                if (availableSpace >= amount)
                {
                    return true;
                }
                amount -= availableSpace;
            }
            var requiredSlots = Mathf.CeilToInt((float)amount / maxStackCount);
            return GetFreeSlotsCount() >= requiredSlots;
        }

        public bool HasItem(ItemTypeEnum item, int amount = 1)
        {
            if (!Container.TryGetValue(item, out var value))
            {
                return false;
            }

            return value.Sum(i => i.StackCount) >= amount;
        }

        public IEnumerable<ItemThing> GetItems(ItemTypeEnum item)
        {
            foreach (var itemThing in Container[item])
            {
                yield return itemThing;
            }
        }

        public IEnumerable<ItemThing> GetAllItems()
        {
            foreach (var item in Container)
            {
                foreach (var itemThing in item.Value)
                {
                    yield return itemThing;
                }
            }
        }

        public int GetItemsAmount(ItemTypeEnum type)
        {
            if (!Container.ContainsKey(type)) return 0;

            return Container[type].Sum(i => i.StackCount);
        }

        public int GetOccupiedSlotsCount()
        {
            return Container.Sum(s => s.Value.Count);
        }

        public int GetFreeSlotsCount()
        {
            return Size - GetOccupiedSlotsCount();
        }
    }
}