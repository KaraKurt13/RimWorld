using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Infrastructure;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public static class EventManager
{
    public static class UIEvent
    {
        public static UnityEvent<Thing> ContainerOpened = new UnityEvent<Thing>();

        public static UnityEvent StorageChanged = new UnityEvent();
    }

    public static class InventoryEvent
    {
        public static UnityEvent<ItemTypeEnum, int> ItemPickedUp = new UnityEvent<ItemTypeEnum, int>();
    }
}
