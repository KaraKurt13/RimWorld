using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Main.Modifiers
{
    public abstract class WorldTileModifierBase
    {
        public abstract void Apply();

        public abstract void Unapply();
    }
}