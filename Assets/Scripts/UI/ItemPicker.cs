using Assets.Scripts.Helpers;
using Assets.Scripts.Objects;
using Assets.Scripts.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ItemPicker : MonoBehaviour
{
    public GameObject ItemPrefab;

    public static ItemPicker Instance;

    public Transform Container;

    public bool IsActive = false;

    private void Awake()
    {
        Instance = this;
        Hide();
    }

    // Add later bool for close on click check (if required)
    public static void Draw(Vector3 point, Action<ItemThing> actionOnClick, Func<ItemThing, bool> itemFilter = null)
    {
        UnityHelper.DestroyAllChildren(Instance.gameObject.transform);
        
        var items = Find.Player.Inventory.GetAllItems();
        if (itemFilter != null)
            items = items.Where(i => itemFilter(i));

        foreach (var item in items)
        {
            var icon = Instantiate(Instance.ItemPrefab, Instance.Container).GetComponent<ItemBorderedIcon>();
            icon.SetSprite(item.Type.Sprite);
            icon.Button.onClick.AddListener(() => {
                actionOnClick(item);
                Hide();
            });
        }
        Instance.gameObject.transform.position = point;
        Instance.gameObject.SetActive(true);
        Instance.IsActive = true;
    }

    public static void Hide()
    {
        UnityHelper.DestroyAllChildren(Instance.gameObject.transform);
        Instance.gameObject.SetActive(false);
        Instance.IsActive = false;
    }
}
