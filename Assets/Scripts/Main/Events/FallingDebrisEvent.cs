using Assets.Scripts.Helpers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Main.Events
{
    public class FallingDebrisEvent : EventBase
    {
        public override string Name => "Falling debris";

        public override EventTypeEnum Type => EventTypeEnum.FallingDebris;

        public override EventDangerLevel DangerLevel => EventDangerLevel.Safe;

        public override void Execute()
        {
            Debug.Log("Falling debris!");
            Find.InterfaceController.EventMessagesComponent.DrawEventMessage(this);
        }
    }
}