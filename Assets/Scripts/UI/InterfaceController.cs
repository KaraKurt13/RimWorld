using Assets.Scripts.Helpers;
using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Properties;
using Assets.Scripts.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.UI
{
    public class InterfaceController : MonoBehaviour
    {
        public Engine Engine;

        public SelectionInterface SelectionInterface;

        public DeviceComponentsController DeviceComponentsController;
        public TerminalComponentsController TerminalComponentsController;

        public ConstructionMenuComponent ConstructionMenuComponent;
        public SelectionModesComponent SelectionModesComponent;

        public PlayerInventoryComponent PlayerInventoryComponent;
        public PlayerStatsComponent PlayerStatsComponent;

        public ActionBarComponent ActionBarComponent;
        public CraftingStationComponent CraftingStationComponent;

        public EventMessagesComponent EventMessagesComponent;

        public InspectWindow InspectWindow;

        public PrimaryInterfaceComponentEnum CurrentPrimaryComponent;

        [SerializeField]
        private ItemPicker _itemPicker;

        public void NotifyChange()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                PlayerInventoryComponent.Hide();
                CraftingStationComponent.Hide();
                DeviceComponentsController.HideAll();
                TerminalComponentsController.HideAll();
                ConstructionMenuComponent.Hide();
            }
            
            ConstructionMenuComponent.ShowIf(CurrentPrimaryComponent == PrimaryInterfaceComponentEnum.ConstructionMenu);
            PlayerInventoryComponent.ShowIf(CurrentPrimaryComponent == PrimaryInterfaceComponentEnum.Inventory);
            PlayerStatsComponent.ShowIf(CurrentPrimaryComponent == PrimaryInterfaceComponentEnum.None);
            SelectionModesComponent.ShowIf(CurrentPrimaryComponent == PrimaryInterfaceComponentEnum.None);
            ActionBarComponent.ShowIf(Find.Player.CurrentAction != ActionTypeEnum.None);
            DeviceComponentsController.ComponentsUpdate();
            TerminalComponentsController.ComponentsUpdate();
            if (Find.Player.InteractedThing is Building building)
            {
                CraftingStationComponent.ShowIf(building.Property?.Type == PropertyEnum.CraftingStation);
            }
        }

        public void Init()
        {
            InspectWindow.Init();
            DeviceComponentsController.Init();
            PlayerInventoryComponent.Init();
            _itemPicker.Init();
        }

        public bool HasMovementBlockingInterface()
        {
            if (PlayerInventoryComponent.isActiveAndEnabled) return true;
            if (DeviceComponentsController.isActiveAndEnabled) return true;

            return false;
        }

        public void SetPrimaryComponent(PrimaryInterfaceComponentEnum primaryComponent)
        {
            if (CurrentPrimaryComponent != PrimaryInterfaceComponentEnum.None) return;
            CurrentPrimaryComponent = primaryComponent;
            NotifyChange();
        }

        public void ResetPrimaryComponent()
        {
            CurrentPrimaryComponent = PrimaryInterfaceComponentEnum.None;
            NotifyChange();
        }
    }
}