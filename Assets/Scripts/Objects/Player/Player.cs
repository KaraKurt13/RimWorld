using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.Events;
using Assets.Scripts.Objects.Properties;
using Assets.Scripts.Main;
using Assets.Scripts.Objects;

public class Player : MonoBehaviour
{
    public Engine Engine;

    public Transform Transform;

    public Rigidbody2D RigidBody;

    public ItemsContainer Inventory;

    public PlayerMovement PlayerMovement;

    public CraftingSystem CraftingSystem;

    public ActionTypeEnum CurrentAction = ActionTypeEnum.None;

    public int VisionRange = 13;

    public float OxygenValue = 10, MaxOxygenValue = 10;

    public Tile CurrentTile;

    public float _timeForActionFinish;

    private Thing _interactedObject;

    private OrderObject _interactedOrder;

    public void Init()
    {
        Inventory = new ItemsContainer(18);
        CraftingSystem = new CraftingSystem(Engine, this);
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

        if (CurrentAction != ActionTypeEnum.None)
        {
            Action();
        }
    }

    public void CancelAction()
    {
        CurrentAction = ActionTypeEnum.None;
        _interactedObject = null;
        _interactedOrder = null;
    }

    public void OxygenTick()
    {
        OxygenValue = Mathf.Clamp(OxygenValue - 0.25f, 0, 10);
        var tileOxygen = CurrentTile.OxygenValue;

        float oxygenToGet = 0;
        if (CurrentTile.OxygenValue > 0) // Later add property of oxygen taking, it will increase with modules updates
        {
            if (tileOxygen > 0.5)
            {
                oxygenToGet = 10 - OxygenValue > 0.5f ? 0.5f : 10 - OxygenValue;
            }
            else
            {
                oxygenToGet = 10 - OxygenValue > CurrentTile.OxygenValue ? CurrentTile.OxygenValue : 10 - OxygenValue;
            }

            OxygenValue += oxygenToGet;
            CurrentTile.DecreaseOxygen(oxygenToGet);
        }

        if (OxygenValue < 0)
        { 
            // Dosomething
        }
    }

    public void InteractWithObject(Thing obj)
    {
        switch (obj.ThingCategory)
        {
            case ThingCategoryEnum.Building:
                {
                    var building = obj.GetComponent<Thing>();
                    InteractWithBuilding(building);
                    break; 
                }

            case ThingCategoryEnum.DroppedItem:
                {
                    var droppedItem = obj.GetComponent<DroppedItem>();
                    droppedItem.PickUp(Inventory);
                    break;
                }
            case ThingCategoryEnum.GatheringObject:
                {
                    var gatheringObject = obj.GetComponent<Thing>();
                    StartGathering(gatheringObject);
                    break;
                }
        }
    }

    public void InteractWithOrder(OrderObject order)
    {
        CurrentAction = ActionTypeEnum.Order;
        _interactedObject = null;
        _interactedOrder = order;
        _timeForActionFinish = 2f;
    }

    private void InteractWithBuilding(Thing building)
    {
        switch (building.Type.InteractionType)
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
                    // Call UI controller method to open device depending on its type
                    Engine.InterfaceController.DisplayDeviceInterface(building);
                    break;
                }
            case BuildingInteractionTypeEnum.CraftingStation:
                {
                    Engine.InterfaceController.DisplayCraftingStation(building);
                    break;
                }
            case BuildingInteractionTypeEnum.Door:
                {
                    var prop = (Door)building.Properties[PropertyTypeEnum.Door]; // temp, TODO: later add check for different doors
                    prop.ToggleDoor();
                    Engine.CurrentWorld.UpdatePlayerVision();
                    break;
                }
        }
    }

    private void StartGathering(Thing obj)
    {
        CurrentAction = ActionTypeEnum.Gathering;
        _interactedObject = obj;
        _timeForActionFinish = 2f;
    }

    private void Action()
    {
        _timeForActionFinish -= Time.deltaTime;

        Debug.Log(_timeForActionFinish);
        // Display progress on progress bar
        
        if (_timeForActionFinish <= 0)
        {
            CompleteAction();
        }
    }

    private void CompleteAction()
    {
        switch (CurrentAction)
        {
            case ActionTypeEnum.Gathering:
                {
                    var gatheringObject = (Thing)_interactedObject;
                    //gatheringObject.CompleteGathering();
                    _interactedObject = null;
                    break;
                }
            case ActionTypeEnum.Order:
                {
                    _interactedOrder.CompleteOrder();
                    _interactedOrder = null;
                    break;
                }
        }

        CurrentAction = ActionTypeEnum.None;
    }

    public void DropItem(ItemTypeEnum item)
    {
        var currentTile = Engine.CurrentWorld.GetTile(Transform.position);
        var itemAmount = Inventory.Container[item];

        if(DataLibrary.Items[item].IsStackable) // Try to find another droppedItem of this type
        {
            var filledTiles = currentTile.GetAllNeighbours().Where(x => x.Thing != null && x.Thing.ThingCategory == ThingCategoryEnum.DroppedItem).ToList();
            if (currentTile.Thing != null && currentTile.Thing.ThingCategory == ThingCategoryEnum.DroppedItem) filledTiles.Prepend(currentTile);
            foreach (var fTile in filledTiles)
            {
                var droppedItem = fTile.Thing as DroppedItem;
                if (droppedItem.ItemType == item)
                {
                    Engine.CreateDroppedItem(item, itemAmount, fTile);
                    Inventory.Remove(item, itemAmount);
                    return;
                }
            }
        }
       
        if (currentTile.Thing == null)
        {
            Engine.CreateDroppedItem(item, itemAmount, currentTile);
            Inventory.Remove(item, itemAmount);
            return;
        }
        
        var tile = currentTile.GetAllNeighbours().Where(x => x.Thing == null).First();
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
