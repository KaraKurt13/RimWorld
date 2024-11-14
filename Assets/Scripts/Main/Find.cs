using Assets.Scripts.Main;
using Assets.Scripts.Main.AIAgression;
using Assets.Scripts.Main.Events;
using Assets.Scripts.Main.Weather;
using Assets.Scripts.UI;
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

        public static WeatherSystem WeatherSystem;

        public static TemperatureSystem TemperatureSystem;

        public static InterfaceController InterfaceController;

        public static AIAggressionController AIAgressionController;
    }
}