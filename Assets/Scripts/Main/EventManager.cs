using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public static class EventManager
{
    public static class PlayerEvent
    {
        public static UnityEvent<Tile> PlayerTileChanged = new UnityEvent<Tile>();
    }

    public static class UIEvent
    {
        public static UnityEvent<Building> ContainerOpened = new UnityEvent<Building>();

        public static UnityEvent StorageChanged = new UnityEvent();
    }

    public static class InventoryEvent
    {
        public static UnityEvent<ItemTypeEnum, int> ItemPickedUp = new UnityEvent<ItemTypeEnum, int>();      
    }




}
