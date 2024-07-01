using System.Collections;
using System.Collections.Generic;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class MineableResourcePropertyType : PropertyType
    {
        public override PropertyTypeEnum Type => PropertyTypeEnum.MineableResource;

        public List<ItemDrop> ItemDrop { get; set; }

        public override void InitProperty(Building building)
        {
            throw new System.NotImplementedException();
        }
    }
}