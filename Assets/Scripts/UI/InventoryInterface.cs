using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using UnityEngine.Events;
using Assets.Scripts.Objects.Properties;
using Assets.Scripts.Objects;

namespace Assets.Scripts.UI
{
    public class InventoryInterface : MonoBehaviour
    {
        public Engine Engine;

        public InterfaceController InterfaceController;

        public Transform PlayerInventorySlots, ContainerInventorySlots;

        public GameObject SlotPrefab;

        public GameObject Interface, PlayerInventoryInterface, DescriptionInterface, ContainerInterface;

        public TextMeshProUGUI D_Name, D_ItemDescription;

        public Button DropButton;

        private ItemsContainer _currentContainer;

        private List<StorageSlot> _playerSlots = new List<StorageSlot>();

        private List<StorageSlot> _containerSlots = new List<StorageSlot>();

        public void Init()
        {
            EventManager.UIEvent.StorageChanged.AddListener(DisplayItems);
            EventManager.UIEvent.ContainerOpened.AddListener(DisplayBuildingContainer);
            var slotsCount = Engine.Player.Inventory.Size;
            for (int i = 0; i < slotsCount; i++)
            {
                var slot = Instantiate(SlotPrefab, PlayerInventorySlots).GetComponent<StorageSlot>();
                slot.ItemType = ItemTypeEnum.None;
                _playerSlots.Add(slot);
            }
            ClearItemInfo();
        }

        public void ToggleInventoryUI()
        {
            Interface.SetActive(!Interface.activeSelf);
            PlayerInventoryInterface.SetActive(!ContainerInterface.activeSelf);
            DescriptionInterface.SetActive(true);
            ContainerInterface.SetActive(false);
            _currentContainer = null;
            switch (Interface.activeSelf)
            {
                case true:
                    {
                        DisplayItems();
                        Engine.Player.PlayerMovement.IsControllable = false;
                        break;
                    }
                case false:
                    {
                        ClearItemInfo();
                        Engine.Player.PlayerMovement.IsControllable = true;
                        break;
                    }
            }
        }

        public void DisplayBuildingContainer(Thing building)
        {
            ToggleInventoryUI();
            ContainerInterface.SetActive(true);
            DescriptionInterface.SetActive(false);
            ClearContainerSlots();
            _currentContainer = building.Property as ItemsContainer;
            DisplayContainerItems();
        }

        private void DisplayItems()
        {
            ClearItemSlots();
            ClearItemInfo();
            var items = Engine.Player.Inventory.Container.ToList();
            var index = 0;
            foreach (var item in items)
            {
                var slot = _playerSlots[index];
                if (slot.ItemType == item.Key) continue;
                var itemData = DataLibrary.Items[item.Key];
                slot.Image.sprite = itemData.Sprite;
                slot.ItemType = item.Key;
                slot.Button.onClick.RemoveAllListeners();
                if (_currentContainer != null)
                {
                    slot.Button.onClick.AddListener(() => { Engine.Player.PutItemToContainer(_currentContainer, slot.ItemType); });
                }
                else
                {
                    slot.Button.onClick.AddListener(() => { DisplayItemInfo(itemData); });
                }

                slot.Amount.gameObject.SetActive(true);
                slot.Amount.text = item.Value.ToString();
                index++;
            }

            if (_currentContainer != null)
            {
                DisplayContainerItems();
            }
        }

        private void DisplayContainerItems()
        {
            ClearContainerSlots();
            for (int i = 0; i < _currentContainer.Size; i++)
            {
                var slot = Instantiate(SlotPrefab, ContainerInventorySlots).GetComponent<StorageSlot>();
                _containerSlots.Add(slot);
            }

            int index = 0;
            var player = Engine.Player;
            var playerInv = player.Inventory;
            foreach (var item in _currentContainer.Container)
            {
                var itemObject = DataLibrary.Items[item.Key];
                var slot = _containerSlots[index];
                slot.Amount.gameObject.SetActive(true);
                slot.Amount.text = item.Value.ToString();
                slot.Image.sprite = itemObject.Sprite;
                slot.Button.onClick.AddListener(() =>
                {
                    _currentContainer.TakeItemFromContainer(playerInv, item.Key);
                });
                index++;
            }

            foreach (var slot in _playerSlots)
            {
                if (slot.ItemType != ItemTypeEnum.None)
                {
                    slot.Button.onClick.RemoveAllListeners();
                    slot.Button.onClick.AddListener(() => { player.PutItemToContainer(_currentContainer, slot.ItemType); });
                }
            }
        }

        private void DisplayItemInfo(Item item)
        {
            ClearItemInfo();
            D_Name.text = item.Name;
            D_ItemDescription.text = item.Description;
            DropButton.onClick.AddListener(() => { Engine.Player.DropItem(item.Type); });
            DropButton.gameObject.SetActive(true);
        }

        private void ClearItemInfo()
        {
            D_Name.text = "";
            D_ItemDescription.text = "";
            DropButton.onClick.RemoveAllListeners();
            DropButton.gameObject.SetActive(false);
        }

        private void ClearItemSlots()
        {
            foreach (var slot in _playerSlots)
            {
                slot.Image.sprite = null;
                slot.ItemType = ItemTypeEnum.None;
                slot.Button.onClick.RemoveAllListeners();
                slot.Amount.gameObject.SetActive(false);
            }
        }

        private void ClearContainerSlots()
        {
            _containerSlots.Clear();
            foreach (Transform slot in ContainerInventorySlots)
            {
                Destroy(slot.gameObject);
            }
        }
    }
}