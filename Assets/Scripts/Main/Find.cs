using Assets.Scripts.Main;
using Assets.Scripts.Main.Events;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Helpers
{
    public static class Find
    {
        public static Engine Engine;

        public static Player Player;

        public static TimeController TimeController;

        public static WorldTile CurrentWorld;

        public static GameEventSystem EventSystem;
    }
}