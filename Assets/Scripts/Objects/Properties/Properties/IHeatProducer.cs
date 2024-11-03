using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public interface IHeatProducer
    {
        public int BasicHeatProducing { get; set; }

        public int CurrentGeneration { get; }
    }
}