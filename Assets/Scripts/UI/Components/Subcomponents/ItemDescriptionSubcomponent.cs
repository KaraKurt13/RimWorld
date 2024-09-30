using Assets.Scripts.Helpers;
using Assets.Scripts.Objects;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
    public class ItemDescriptionSubcomponent : MonoBehaviour
    {
        public Engine Engine;

        public TextMeshProUGUI Name, Description;

        public Button DropButton, UseButton;

        public void Undraw()
        {
            Name.text = string.Empty;
            Description.text = string.Empty;
            DropButton.onClick.RemoveAllListeners();
            DropButton.gameObject.SetActive(false);
            UseButton.onClick.RemoveAllListeners();
            UseButton.gameObject.SetActive(false);
        }

        public void Draw(ItemThing item)
        {
            var type = item.Type;
            Name.text = type.Name;
            Description.text = type.Description;
            DropButton.onClick.AddListener(() => { Engine.Player.DropItem(item); });
            DropButton.gameObject.SetActive(true);
            if (type.Usage != null)
            {
                UseButton.gameObject.SetActive(true);
                UseButton.onClick.AddListener(() => { 
                    item.Type.Usage.Use(Find.Player.Inventory, item);
                    Engine.InterfaceController.NotifyChange();
                });
            }
        }
    }
}