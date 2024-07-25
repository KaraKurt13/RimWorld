using System;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class ItemsContainer : Property
    {
        public Dictionary<ItemTypeEnum, int> Container = new();

        public int Size { get; private set; }

        public string Name { get; private set; }

        public override PropertyTypeEnum Type => PropertyTypeEnum.ItemsContainer;

        public ItemsContainer(ExpandoObject parameters, Thing thing) : base(parameters, thing)
        {
            Name = thing.Name;
            Add(ItemTypeEnum.Stone, 1);
            Add(ItemTypeEnum.Metal, 2);
            Add(ItemTypeEnum.BasicComponent, 3);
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

        public void TakeItemFromContainer(UnitContainer playerInventory, ItemTypeEnum type)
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
