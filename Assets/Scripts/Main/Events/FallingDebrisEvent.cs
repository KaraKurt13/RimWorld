using Assets.Scripts.Helpers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Main.Events
{
    public class FallingDebrisEvent : InstantEvent
    {
        public override string Name => "Falling debris";

        public override EventTypeEnum Type => EventTypeEnum.FallingDebris;

        public override EventDangerLevel DangerLevel => EventDangerLevel.Safe;

        public override string Description => "{0} has begun! Around {1} felt in your region.";

        public override int MinimumAgressionLevel => 0;

        private int _debrisAmount;

        public override void Execute()
        {
            Find.InterfaceController.EventMessagesComponent.DrawEventMessage(this);
        }

        public override void GenerateRandomValues()
        {
            _debrisAmount = Random.Range(4, 8);
        }

        public override string GetDescription()
        {
            return string.Format(Description, Name, _debrisAmount);
        }
    }
}