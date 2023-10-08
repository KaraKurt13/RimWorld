using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class InventoryInterface : MonoBehaviour
{
    public Engine Engine;

    public InterfaceController InterfaceController;

    public Transform SlotsContainer;

    public GameObject SlotPrefab;

    public GameObject Interface;

    public TextMeshProUGUI D_Name, D_ItemDescription;

    private List<StorageSlot> PlayerSlots;

    private List<StorageSlot> StorageSlots;

    private void Start()
    {
        Init();
    }

    public void Init()
    {
        Engine.Player.Inventory.StorageChanged += DisplayItems;
        PlayerSlots = new List<StorageSlot>();
        var slotsCount = Engine.Player.Inventory.Size;
        for (int i = 0; i < slotsCount; i++)
        {
            var slot = Instantiate(SlotPrefab, SlotsContainer).GetComponent<StorageSlot>();
            PlayerSlots.Add(slot);
        }
        ClearItemInfo();
    }

    public void ToggleInventoryUI()
    {
        Interface.SetActive(!Interface.activeSelf);
        switch(Interface.activeSelf)
        {
            case true:
                {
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

    private void DisplayItems()
    {
        Debug.Log("Update~!");
        var items = Engine.Player.Inventory.Container;
        var itemsData = Engine.Resources.ItemsPrefabs.Prefabs;
        var index = 0;
        foreach(var item in items)
        {
            var slot = PlayerSlots[index];
            if (slot.ItemType == item.Key) continue;
            var itemData = itemsData[item.Key];
            slot.Image.sprite = itemData.Sprite;
            slot.Button.onClick.AddListener(() => { DisplayItemInfo(itemData); });
            slot.Amount.gameObject.SetActive(true);
            slot.Amount.text = item.Value.ToString();
        }
    }

    private void DisplayItemInfo(Item item)
    {
        D_Name.text = item.Name;
        D_ItemDescription.text = item.Description;
    }

    private void ClearItemInfo()
    {
        D_Name.text = "";
        D_ItemDescription.text = "";
    }

    private void ClearItemSlots()
    {

    }
}
