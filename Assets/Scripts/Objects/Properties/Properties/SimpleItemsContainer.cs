using System;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class SimpleItemsContainer : Property , IItemsContainer
    {
        public Dictionary<ItemTypeEnum, int> Container { get; set; } = new();

        public int Size { get; set; }

        public string Name { get; private set; }

        public override PropertyEnum Type => PropertyEnum.SimpleItemsContainer;

        public override PropertyCategoryEnum Category => PropertyCategoryEnum.ItemsContainer;

        public SimpleItemsContainer(ExpandoObject parameters, Thing thing) : base(parameters, thing)
        {
            Name = thing.Name;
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

        public void MoveItemToAnotherContainer(IItemsContainer container, ItemTypeEnum type)
        {
            if (!container.ItemCanBeAdded(type))
            {
                return;
            }

            var amount = Container[type];
            container.Add(type, amount);
            Remove(type, amount);
        }
    }
}
