using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Main.Events
{
    public abstract class EventBase
    {
        public abstract string Name { get; }

        public abstract string Description { get; }

        public abstract EventTypeEnum Type { get; }

        public abstract EventDangerLevel DangerLevel { get; }

        public abstract int MinimumAgressionLevel { get ;}

        public Tile EventTile { get; protected set; }

        public abstract void Execute();

        public abstract string GetDescription();

        public abstract void GenerateRandomValues();
    }
}