using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Units.Behaviour.Targets
{
    public abstract class Target
    {
        public abstract Vector2 Point();

        public virtual Vector2 Point(Vector2 from) { return Point(); }

        public abstract bool IsValid();
    }
}