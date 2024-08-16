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

public class Player : MonoBehaviour
{
    public Engine Engine;

    public Transform Transform;

    public Rigidbody2D RigidBody;

    public UnitContainer Inventory;

    public PlayerMovement PlayerMovement;

    public CraftingSystem CraftingSystem;

    private Dictionary<VisionModifierTypeEnum, VisionModifierBase> VisionModifiers = new();

    public ActionTypeEnum CurrentAction = ActionTypeEnum.None;

    public Tile CurrentTile;

    public Light2D Light;

    public void Init()
    {
        var tile = GameManager.CurrentWorldTile.PlayerSpawnPoint;
        SetPosition(Engine.CurrentWorld.GetTile(tile.x, tile.y).Center);
        CurrentTile = Engine.CurrentWorld.GetTile(Transform.position);

        VisionRange = _basicVisionRange;
        VisionModifiers.Add(VisionModifierTypeEnum.TimeOfDayModifier, new TimeOfDayVisionModifier(this, Engine.TimeController.CurrentTimeOfDay));
        UpdateVision();
        UpdatePlayerLight(Engine.TimeController.CurrentTimeOfDay);

        Inventory = new UnitContainer(18);
        CraftingSystem = new CraftingSystem(Engine, this);

        Engine.InterfaceController.NotifyChange();
    }

    public void TimeOfDayUpdate(TimeOfDay time)
    {
        var mod = VisionModifiers[VisionModifierTypeEnum.TimeOfDayModifier] as TimeOfDayVisionModifier;
        mod.UpdateModifier(time);
        UpdateVision();
        UpdatePlayerLight(time);
    }

    private void UpdatePlayerLight(TimeOfDay time)
    {
        Light.enabled = time == TimeOfDay.Night ? true : false;
    }

    public int VisionRange;
    private int _basicVisionRange = 12;
    private int _minVisionRange = 2, _maxVisionRange = 16;

    private void UpdateVision()
    {
        var totalMod = 0;
        foreach (var mod in VisionModifiers.Values)
        {
            totalMod += mod.ModifierValue;
        }
        VisionRange = Mathf.Clamp(_basicVisionRange + totalMod, _minVisionRange, _maxVisionRange);
        Engine.VisionController.UpdatePlayerVision();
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

        if (CurrentAction != ActionTypeEnum.None)
        {
            Action();
        }
    }

    public void SetPosition(Vector2 pos)
    {
        Transform.position = pos;
    }

    #region Oxygen
    public float OxygenValue = 10, MaxOxygenValue = 10;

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
    #endregion Oxygen

    #region Items
    public void DropItem(ItemTypeEnum item)
    {
        var currentTile = Engine.CurrentWorld.GetTile(Transform.position);
        var itemAmount = Inventory.Container[item];

        if (DataLibrary.Items[item].IsStackable) // Try to find another droppedItem of this type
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
                    Engine.InterfaceController.NotifyChange();
                    return;
                }
            }
        }

        if (currentTile.Thing == null)
        {
            Engine.CreateDroppedItem(item, itemAmount, currentTile);
            Inventory.Remove(item, itemAmount);
            Engine.InterfaceController.NotifyChange();
            return;
        }

        var tile = currentTile.GetAllNeighbours().Where(x => x.Thing == null).First();
        if (tile == null) return;
        Engine.CreateDroppedItem(item, itemAmount, tile);
        Inventory.Remove(item, itemAmount);
        Engine.InterfaceController.NotifyChange();
    }

    public void PutItemToContainer(SimpleItemsContainer container, ItemTypeEnum type)
    {
        if (!container.ItemCanBeAdded(type))
        {
            return;
        }

        var amount = Inventory.Container[type];
        container.Add(type, amount);
        Inventory.Remove(type, amount);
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
                    var building = thing;
                    InteractWithBuilding(building);
                    break;
                }

            case ThingCategoryEnum.DroppedItem:
                {
                    var droppedItem = thing.GetComponent<DroppedItem>();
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

    private void InteractWithBuilding(Thing building)
    {
        if (building.Property == null) return;
        InteractedThing = building;
        switch (building.Property.Type)
        {
            case PropertyEnum.SimpleItemsContainer:
                EventManager.UIEvent.ContainerOpened?.Invoke(building);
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
