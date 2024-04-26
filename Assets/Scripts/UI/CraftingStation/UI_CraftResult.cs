using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_CraftResult : MonoBehaviour
{
    public TextMeshProUGUI Amount;

    public Image Sprite;

    public void DisplayResult(Sprite sprite, int amount)
    {
        Sprite.sprite = sprite;
        Amount.text = amount.ToString();
    }
}
