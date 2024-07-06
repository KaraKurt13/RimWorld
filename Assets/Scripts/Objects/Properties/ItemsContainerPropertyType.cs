using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class ItemsContainerPropertyType : PropertyType
    {
        public override PropertyTypeEnum Type => PropertyTypeEnum.ItemsContainer;

        public int Size;

        public override void InitProperty(Thing thing)
        {
            var container = new ItemsContainer(Size);
            thing.Properties.Add(Type, container);
        }
    }
}