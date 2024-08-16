using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.UI
{
    public class PlayerInventoryComponent : ComponentBase
    {
        public Transform Slots;

        public GameObject SlotPrefab;

        public ItemDescriptionSubcomponent ItemDescriptionSubcomponent;

        public ItemsContainerSubcomponent ItemsContainerSubcomponent;

        private List<StorageSlot> _inventorySlots = new();

        public void Init()
        {
            var slotsCount = Engine.Player.Inventory.Size;
            for (int i = 0; i < slotsCount; i++)
            {
                var slot = Instantiate(SlotPrefab, Slots).GetComponent<StorageSlot>();
                slot.ItemType = ItemTypeEnum.None;
                _inventorySlots.Add(slot);
            }
        }    

        protected override void Draw()
        {
            if (Engine.Player.InteractedThing?.Property?.Type == PropertyEnum.SimpleItemsContainer)
                DrawItemsContainer();
            else DrawPlayerInventory();
        }

        protected override void Refresh()
        {

        }

        protected override void Undraw()
        {

        }

        private void UndrawItemSlots()
        {
            foreach (var slot in _inventorySlots)
            {
                slot.Sprite.sprite = null;
                slot.Rarity.color = Constants.RarityColors[ItemRarity.None];
                slot.ItemType = ItemTypeEnum.None;
                slot.Button.onClick.RemoveAllListeners();
                slot.Amount.gameObject.SetActive(false);
            }
        }

        private void DrawPlayerInventory()
        {
            UndrawItemSlots();
            ItemDescriptionSubcomponent.Undraw();
            ItemsContainerSubcomponent.Undraw();

            var items = Engine.Player.Inventory.Container.ToList();
            var index = 0;
            foreach (var item in items)
            {
                var slot = _inventorySlots[index];
                if (slot.ItemType == item.Key) continue;
                var itemData = DataLibrary.Items[item.Key];
                slot.Sprite.sprite = itemData.Sprite;
                slot.Rarity.color = Constants.RarityColors[itemData.Rarity];
                slot.ItemType = item.Key;
                slot.Button.onClick.RemoveAllListeners();
                slot.Button.onClick.AddListener(() => { ItemDescriptionSubcomponent.Draw(item.Key); });
                slot.Amount.gameObject.SetActive(true);
                slot.Amount.text = item.Value.ToString();
                index++;
            }
        }

        private void DrawItemsContainer()
        {
            var currentContainer = Engine.Player.InteractedThing.Property as SimpleItemsContainer;
            ItemsContainerSubcomponent.Draw(currentContainer);
            ItemDescriptionSubcomponent.Undraw();
            UndrawItemSlots();
            
            var items = Engine.Player.Inventory.Container.ToList();
            var index = 0;
            foreach (var item in items)
            {
                var slot = _inventorySlots[index];
                if (slot.ItemType == item.Key) continue;
                var itemData = DataLibrary.Items[item.Key];
                slot.Sprite.sprite = itemData.Sprite;
                slot.Rarity.color = Constants.RarityColors[itemData.Rarity];
                slot.ItemType = item.Key;
                slot.Button.onClick.RemoveAllListeners();
                slot.Button.onClick.AddListener(() => { Engine.Player.PutItemToContainer(currentContainer, slot.ItemType); });
                slot.Amount.gameObject.SetActive(true);
                slot.Amount.text = item.Value.ToString();
                index++;
            }
        }
    }
}