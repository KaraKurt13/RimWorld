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

            ConstructionMenuComponent.ShowIf(Input.GetKeyDown(KeyCode.B));
            PlayerStatsComponent.ShowIf(!ConstructionMenuComponent.isActiveAndEnabled);
            SelectionModesComponent.ShowIf(!ConstructionMenuComponent.isActiveAndEnabled && !PlayerInventoryComponent.isActiveAndEnabled);
            ActionBarComponent.ShowIf(Engine.Player.CurrentAction != ActionTypeEnum.None);
            PlayerInventoryComponent.ShowIf(Input.GetKeyDown(KeyCode.I)
                || Engine.Player.InteractedThing?.Property?.Type == PropertyEnum.SimpleItemsContainer); ;
            DeviceComponentsController.ComponentsUpdate();
            TerminalComponentsController.ComponentsUpdate();
            CraftingStationComponent.ShowIf(Engine.Player.InteractedThing?.Property?.Type == PropertyEnum.CraftingStation);
        }

        public void Init()
        {
            DeviceComponentsController.Init();
            PlayerInventoryComponent.Init();
        }

        public bool HasMovementBlockingInterface()
        {
            if (PlayerInventoryComponent.isActiveAndEnabled) return true;
            if (DeviceComponentsController.isActiveAndEnabled) return true;

            return false;
        }
    }
}