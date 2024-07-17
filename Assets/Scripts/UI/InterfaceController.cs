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
        public PlayerInventoryComponent PlayerInventoryComponent;
        public ActionBarComponent ActionBarComponent;

        public UI_CraftingStation UI_CraftingStation;



        public void NotifyChange()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                PlayerInventoryComponent.Hide();
                DeviceComponentsController.HideAll();
                return;
            }
            ActionBarComponent.ShowIf(Engine.Player.CurrentAction != ActionTypeEnum.None);
            PlayerInventoryComponent.ShowIf(Input.GetKeyDown(KeyCode.I)
                || Engine.Player.InteractedThing?.Property?.Type == PropertyTypeEnum.ItemsContainer); ;
            DeviceComponentsController.ComponentsUpdate();

        }

        public void Init()
        {
            DeviceComponentsController.Init();
            PlayerInventoryComponent.Init();
        }

        public void DisplayCraftingStation(Thing building)
        {
            var craftingStation = (CraftingStation)building.Property;
            UI_CraftingStation.DisplayCraftableStationInterface(craftingStation);
        }
    }
}