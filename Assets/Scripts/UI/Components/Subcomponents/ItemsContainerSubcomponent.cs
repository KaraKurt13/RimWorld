using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Assets.Scripts.UI
{
    public class ItemsContainerSubcomponent : MonoBehaviour
    {
        public Engine Engine;

        public GameObject SlotPrefab;

        public TextMeshProUGUI ContainerName;

        public Transform Slots;

        private SimpleItemsContainer _currentContainer;

        private List<StorageSlot> _containerSlots = new();

        public void Draw(SimpleItemsContainer currentContainer)
        {
            UndrawContainerSlots();
            _currentContainer = currentContainer;
            for (int i = 0; i < _currentContainer.Size; i++)
            {
                var slot = Instantiate(SlotPrefab, Slots).GetComponent<StorageSlot>();
                _containerSlots.Add(slot);
            }

            int index = 0;
            var player = Engine.Player;
            var playerInv = player.Inventory;
            foreach (var item in _currentContainer.ItemsContainer.Container)
            {
                var itemObject = DataLibrary.Items[item.Key];
                var slot = _containerSlots[index];
                slot.Amount.gameObject.SetActive(true);
                slot.Amount.text = item.Value.ToString();
                slot.Sprite.sprite = itemObject.Sprite;
                slot.Rarity.color = Constants.RarityColors[itemObject.Rarity];
                slot.Button.onClick.AddListener(() =>
                {
                    _currentContainer.ItemsContainer.MoveItemToAnotherContainer(playerInv, item.Key);
                    Engine.InterfaceController.NotifyChange();
                });
                index++;
            }

            ContainerName.text = _currentContainer.Name;
            gameObject.SetActive(true);
        }

        public void Undraw()
        {
            gameObject.SetActive(false);
            _currentContainer = null;
            ContainerName.text = string.Empty;
            UndrawContainerSlots();
        }

        private void UndrawContainerSlots()
        {
            _containerSlots.Clear();
            
            foreach (Transform slot in Slots)
            {
                Destroy(slot.gameObject);
            }
        }
    }
}