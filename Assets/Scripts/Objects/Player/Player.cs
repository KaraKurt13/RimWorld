using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.Events;

public class Player : MonoBehaviour
{
    public Engine Engine;

    public Transform Transform;

    public Rigidbody2D RigidBody;

    public ItemsContainer Inventory;

    public PlayerMovement PlayerMovement;

    public int VisionRange = 13;

    public Tile CurrentTile;

    public void Init()
    {
        Inventory = new ItemsContainer(18);
        EventManager.InventoryEvent.ItemPickedUp?.AddListener(Inventory.Add);
    }

    private void Update()
    {
        var currentPosition = Transform.position;
        var newTile = Engine.CurrentWorld.GetTile(currentPosition);
        if (newTile != CurrentTile)
        {
            EventManager.PlayerEvent.PlayerTileChanged?.Invoke(newTile);
            CurrentTile = newTile;
            Engine.CurrentWorld.UpdatePlayerVision();
        }
    }

    public void InteractWithObject(Object obj)
    {
        switch (obj.ObjectType)
        {
            case ObjectTypeEnum.Building:
                {
                    var building = obj.GetComponent<Building>();
                    InteractWithBuilding(building);
                    break; 
                }

            case ObjectTypeEnum.DroppedItem:
                {
                    var droppedItem = obj.GetComponent<DroppedItem>();
                    droppedItem.PickUp(Inventory);
                    break;
                }
        }
        
    }

    private void InteractWithBuilding(Building building)
    {
        switch (building.BuildingType.InteractionType)
        {
            case BuildingInteractionTypeEnum.ItemsContainer:
                {
                    EventManager.UIEvent.ContainerOpened?.Invoke(building);
                    break;
                }
            case BuildingInteractionTypeEnum.FluidContainer:
                {
                    // Open fluid container
                    break;
                }
            case BuildingInteractionTypeEnum.Device:
                {
                    // Open device interface
                    break;
                }
        }

    }

    public void DropItem(ItemTypeEnum item)
    {
        var currentTile = Engine.CurrentWorld.GetTile(Transform.position);
        var itemAmount = Inventory.Container[item];

        if(Engine.Resources.ItemsPrefabs.Prefabs[item].IsStackable) // Try to find another droppedItem of this type
        {
            var filledTiles = currentTile.GetNeighbours().Where(x => x.Object != null && x.Object.ObjectType == ObjectTypeEnum.DroppedItem).ToList();
            if (currentTile.Object != null && currentTile.Object.ObjectType == ObjectTypeEnum.DroppedItem) filledTiles.Prepend(currentTile);
            foreach (var fTile in filledTiles)
            {
                var droppedItem = fTile.Object as DroppedItem;
                if (droppedItem.Type == item)
                {
                    Engine.CreateDroppedItem(item, itemAmount, fTile);
                    Inventory.Remove(item, itemAmount);
                    return;
                }
            }
        }
       
        if (currentTile.Object == null)
        {
            Engine.CreateDroppedItem(item, itemAmount, currentTile);
            Inventory.Remove(item, itemAmount);
            return;
        }

        
        var tile = currentTile.GetNeighbours().Where(x => x.Object == null).First();
        if (tile == null) return;
        Engine.CreateDroppedItem(item, itemAmount, tile);
        Inventory.Remove(item, itemAmount);
    }

    public void PutItemToContainer(ItemsContainer container, ItemTypeEnum type)
    {
        if (!container.ItemCanBeAdded(type))
        {
            
            return;
        }

        var amount = Inventory.Container[type];
        container.Add(type, amount);
        Inventory.Remove(type, amount);
    }
}
