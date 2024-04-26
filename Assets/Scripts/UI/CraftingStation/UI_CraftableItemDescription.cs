using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI_CraftableItemDescription : MonoBehaviour
{
    public TextMeshProUGUI NameText, DescriptionText;

    public GameObject DescriptionContainer;

    public void DisplayItemDescription(ItemTypeEnum type)
    {
        var item = DataLibrary.Items[type];
        NameText.text = item.Name;
        DescriptionText.text = item.Description;
        DescriptionContainer.SetActive(true);
    }

    public void ClearItemDescription()
    {
        NameText.text = "";
        DescriptionText.text = "";
        DescriptionContainer.SetActive(false);
    }
}
