using Assets.Scripts.Helpers;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Assets.Scripts.Main.Events
{
    public class AIAgressionEvent : InstantEvent
    {
        public override string Name => "AI agression level has increased!";

        public override string Description => "Agression is Level {0} now! Prepare for consequences!";

        public override EventTypeEnum Type => EventTypeEnum.AIAgression;

        public override EventDangerLevel DangerLevel => EventDangerLevel.Dangerous;

        public override int MinimumAgressionLevel => 0;

        public override void Execute()
        {
            var randomEvent = GetEvent(e => 
            e.MinimumAgressionLevel == Find.AIAgressionController.CurrentAggressionLevel 
            && e.DangerLevel >= EventDangerLevel.Dangerous);
            Find.InterfaceController.EventMessagesComponent.DrawEventMessage(this);
            if (randomEvent == null)
            {
                Debug.LogWarning($"Event not found for level {Find.AIAgressionController.CurrentAggressionLevel}");
                return;
            }
            randomEvent.GenerateRandomValues();
            randomEvent.Execute();
        }

        public override void GenerateRandomValues()
        {

        }

        public override string GetDescription()
        {
            return string.Format(Description, Find.AIAgressionController.CurrentAggressionLevel);
        }

        private EventBase GetEvent(Func<EventBase, bool> pred)
        {
            var eventTypes = Assembly.GetAssembly(typeof(EventBase))
                                 .GetTypes()
                                 .Where(type => typeof(EventBase).IsAssignableFrom(type) && !type.IsAbstract);
            var events = eventTypes
                .Select(t => Activator.CreateInstance(t) as EventBase)
                .Where(i => pred(i))
                .ToList();
            var randomEvent = events.Random();
            return randomEvent;
        }
    }
}