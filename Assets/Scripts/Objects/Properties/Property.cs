using System;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Xml.Serialization;
using Unity.VisualScripting;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public abstract class Property
    {
        public Thing RelatedThing;

        public abstract PropertyEnum Type { get; }

        public abstract PropertyCategoryEnum Category { get; }

        public virtual void Tick()
        {

        }

        public virtual void Init()
        {

        }

        public virtual void OnDestroy()
        {

        }

        public Property(ExpandoObject parameters, Thing thing)
        {
            RelatedThing = thing;
            if (parameters == null) return;

            var type = GetType();
            foreach (var kvp in parameters)
            {
                var property = type.GetProperty(kvp.Key);

                if (property == null)
                {
                    Debug.LogWarning($"Not found property name {kvp.Key} in {type}");
                    continue;
                }

                Debug.Log($"Succesfully added {kvp.Key} to object {type.Name} with value {kvp.Value}");
                var value = kvp.Value;
                Debug.Log(value.GetType());
                property.SetValue(this, value);
            }
        }
    }
}