using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.Events;
using Assets.Scripts.Objects.Properties;
using Assets.Scripts.Main;
using Assets.Scripts.Objects;
using Unity.VisualScripting;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine.Rendering.Universal;
using Assets.Scripts.UI;
using Assets.Scripts.Helpers;
using Assets.Scripts.Objects.Infrastructure;

public class Player : MonoBehaviour
{
    public Engine Engine;

    public Transform Transform;

    public Rigidbody2D RigidBody;

    public ItemsContainer Inventory;

    public Stats Stats;

    public PlayerMovement PlayerMovement;

    public CraftingSystem CraftingSystem;

    public ActionTypeEnum CurrentAction = ActionTypeEnum.None;

    public Animator Animator;

    public Tile CurrentTile;

    public Light2D Light;

    public bool IsAlive = true;

    public void Init()
    {
        var tile = GameManager.CurrentWorldTile.PlayerSpawnPoint;
        SetPosition(Engine.CurrentWorld.GetTile(tile.x, tile.y).Center);
        CurrentTile = Engine.CurrentWorld.GetTile(Transform.position);
        Stats = new Stats(this, Engine);
        Stats.VisionModifiers.Add(VisionModifierTypeEnum.TimeOfDayModifier, new TimeOfDayVisionModifier(this, Find.TimeController.CurrentTimeOfDay));
        Stats.UpdateVision();
        UpdatePlayerLight(Find.TimeController.CurrentTimeOfDay);

        Inventory = new UnitContainer(18);
        CraftingSystem = new CraftingSystem(Engine, this);

        Engine.InterfaceController.NotifyChange();
    }

    public void TimeOfDayUpdate(TimeOfDay time)
    {
        var mod = Stats.VisionModifiers[VisionModifierTypeEnum.TimeOfDayModifier] as TimeOfDayVisionModifier;
        mod.UpdateModifier(time);
        Stats.UpdateVision();
        UpdatePlayerLight(time);
    }

    private void UpdatePlayerLight(TimeOfDay time)
    {
        Light.enabled = time == TimeOfDay.Night ? true : false;
    }

    private void Update()
    {
        var currentPosition = Transform.position;
        var newTile = Engine.CurrentWorld.GetTile(currentPosition);
        if (newTile != CurrentTile)
        {
            CurrentTile = newTile;
            Engine.VisionController.UpdatePlayerVision();
        }

        Stats.VitalsTick();
        Stats.UpdateTemperatureStatus();

        if (CurrentAction != ActionTypeEnum.None)
        {
            Action();
        }
    }

    public void SetPosition(Vector2 pos)
    {
        Transform.position = pos;
    }

    #region Items
    public void DropItem(ItemThing item)
    {
        var currentTile = Engine.CurrentWorld.GetTile(Transform.position);
        var itemAmount = item.StackCount;

        if (item.Type.IsStackable) // Try to find another droppedItem of this type
        {
            var filledTiles = currentTile.GetAllNeighbours().Where(x => x.Building != null && x.Building.ThingCategory == ThingCategoryEnum.DroppedItem).ToList();
            if (currentTile.Building != null && currentTile.Building.ThingCategory == ThingCategoryEnum.DroppedItem) filledTiles.Prepend(currentTile);
            foreach (var fTile in filledTiles)
            {
                var droppedItem = fTile.Building as DroppedItem;
                if (droppedItem.ItemType == item.Type.Type)
                {
                    Engine.CreateDroppedItem(item.Type.Type, itemAmount, fTile);
                    Inventory.Remove(item);
                    Engine.InterfaceController.NotifyChange();
                    return;
                }
            }
        }

        if (currentTile.Building == null)
        {
            Engine.CreateDroppedItem(item.Type.Type, itemAmount, currentTile);
            Inventory.Remove(item);
            Engine.InterfaceController.NotifyChange();
            return;
        }

        var tile = currentTile.GetAllNeighbours().Where(x => x.Building == null).First();
        if (tile == null) return;
        Engine.CreateDroppedItem(item.Type.Type, itemAmount, tile);
        Inventory.Remove(item);
        Engine.InterfaceController.NotifyChange();
    }

    public void PutItemToContainer(SimpleItemsContainer container, ItemThing item)
    {
        if (!container.ItemsContainer.ItemCanBeAdded(item.Type.Type, item.StackCount)) return;

        container.ItemsContainer.Add(item);
        Inventory.Remove(item);
        Engine.InterfaceController.NotifyChange();
    }
    #endregion Items

    #region Interaction
    public Thing InteractedThing;

    private OrderObject _interactedOrder;

    public void InteractWithThing(Thing thing)
    {
        InteractedThing = thing;
        switch (thing.ThingCategory)
        {
            case ThingCategoryEnum.Building:
                {
                    var building = thing as Building;
                    InteractWithBuilding(building);
                    break;
                }

            case ThingCategoryEnum.DroppedItem:
                {
                    var droppedItem = thing as DroppedItem;
                    droppedItem.PickUp(Inventory);
                    InteractedThing = null;
                    break;
                }
            case ThingCategoryEnum.GatheringObject:
                {
                    var gatheringObject = thing;
                    StartGathering(gatheringObject);
                    break;
                }
        }
        Engine.InterfaceController.NotifyChange();
    }

    private void InteractWithBuilding(Building building)
    {
        if (building.Property == null) return;
        switch (building.Property.Type)
        {
            case PropertyEnum.SimpleItemsContainer:
                Engine.InterfaceController.SetPrimaryComponent(PrimaryInterfaceComponentEnum.Inventory);
                break;
            case PropertyEnum.DeviceProperty:
                break;
            case PropertyEnum.CraftingStation:
                Engine.InterfaceController.NotifyChange();
                break;
            case PropertyEnum.SimpleDoor:
                var prop = (SimpleDoor)building.Property; // temp, TODO: later add check for different doors
                prop.ToggleDoor();
                Engine.VisionController.UpdatePlayerVision();
                break;
            case PropertyEnum.OxygenProducer:
                break;
        }
    }

    public void InteractWithOrder(OrderObject order)
    {
        CurrentAction = ActionTypeEnum.Order;
        InteractedThing = null;
        _interactedOrder = order;
        _timeForActionFinish = 2f;
        Engine.InterfaceController.NotifyChange();
    }

    #endregion Interaction

    #region Action

    private void StartGathering(Thing obj)
    {
        CurrentAction = ActionTypeEnum.Gathering;
        InteractedThing = obj;
        _timeForActionFinish = 2f;
    }

    private float _actionProgress = 0f, _timeForActionFinish = 0f;

    public float NormalizedActionProgress;

    private void Action()
    {
        _actionProgress += Time.deltaTime;
        NormalizedActionProgress = _actionProgress / _timeForActionFinish;

        if (_actionProgress >= _timeForActionFinish)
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
                    var gathering = (GatherableResource)InteractedThing.Property;
                    gathering.CompleteGathering();
                    InteractedThing = null;
                    break;
                }
            case ActionTypeEnum.Order:
                {
                    _interactedOrder.CompleteOrder();
                    _interactedOrder = null;
                    break;
                }
        }

        NormalizedActionProgress = 0f;
        _timeForActionFinish = 0f;
        _actionProgress = 0f;
        CurrentAction = ActionTypeEnum.None;
        Engine.InterfaceController.NotifyChange();
    }


    public void CancelAction()
    {
        CurrentAction = ActionTypeEnum.None;
        InteractedThing = null;
        _interactedOrder = null;
        _actionProgress = 0f;
        Engine.InterfaceController.NotifyChange();
    }
    #endregion Action
}
