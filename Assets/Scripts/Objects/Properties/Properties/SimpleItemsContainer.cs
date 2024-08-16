using System;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class SimpleItemsContainer : Property
    {
        public Dictionary<ItemTypeEnum, int> Container = new();

        public int Size { get; private set; }

        public string Name { get; private set; }

        public override PropertyEnum Type => PropertyEnum.SimpleItemsContainer;

        public override PropertyCategoryEnum Category => PropertyCategoryEnum.ItemsContainer;

        public SimpleItemsContainer(ExpandoObject parameters, Thing thing) : base(parameters, thing)
        {
            Name = thing.Name;
        }

        public bool Add(ItemTypeEnum item, int amount)
        {
            if (Container.Count == Size) return false;
            if (Container.ContainsKey(item))
            {
                Container[item] += amount;
                return true;
            }
            Container.Add(item, amount);
            return true;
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
