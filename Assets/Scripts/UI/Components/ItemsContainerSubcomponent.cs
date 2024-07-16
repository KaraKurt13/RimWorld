using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.UI
{
    public class ItemsContainerSubcomponent : MonoBehaviour
    {
        public Engine Engine;

        public GameObject SlotPrefab;

        public Transform Slots;

        private ItemsContainer _currentContainer;

        private List<StorageSlot> _containerSlots = new();

        public void Draw(ItemsContainer currentContainer)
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
                    Engine.InterfaceController.NotifyChange();
                });
                index++;
            }
            gameObject.SetActive(true);
        }

        public void Undraw()
        {
            gameObject.SetActive(false);
            _currentContainer = null;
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