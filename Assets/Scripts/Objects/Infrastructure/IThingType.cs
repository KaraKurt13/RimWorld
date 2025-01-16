using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Infrastructure
{
    public interface IThingType
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public Sprite Sprite { get; set; }

        public bool IsDestructible { get; set; }

        public bool IsObstacle { get; set; }

        public bool IsRotatable { get; set; }

        public float MaxDurability { get; set; }
    }
}