using System;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class SimpleItemsContainer : Property
    {
        public ItemsContainer ItemsContainer { get; private set; }

        public int Size { get; set; }

        public string Name { get; private set; }

        public override PropertyEnum Type => PropertyEnum.SimpleItemsContainer;

        public override PropertyCategoryEnum Category => PropertyCategoryEnum.ItemsContainer;

        public SimpleItemsContainer(ExpandoObject parameters, Thing thing) : base(parameters, thing)
        {
            Name = thing.Name;
        }

        public override void Init()
        {
            Debug.Log(Size);
            ItemsContainer = new ItemsContainer(Size);
        }
    }
}
