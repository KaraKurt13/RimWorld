using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
    public class ItemBorderedIcon : MonoBehaviour
    {
        public Engine Engine;

        public Image Icon, Border, Background;

        public Sprite Image;

        public Button Button;

        public GameObject CornerTextContainer;
        public TextMeshProUGUI CornerText;

        public void SetSprite(Sprite sprite)
        {
            if (Image == sprite) return;
            Image = sprite;
            Icon.sprite = Image;
        }

        public void SetBorderColor(Color color)
        {
            Border.color = color;
        }

        public void SetBackgroundColor(Color color)
        {
            Background.color = color;
        }

        public void SetCornerText(string text)
        {
            if (text == string.Empty)
            {
                CornerTextContainer.SetActive(false);
                return;
            }
            CornerText.text = text;
            CornerTextContainer.SetActive(true);
        }
    }
}