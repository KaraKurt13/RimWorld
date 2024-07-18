using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Assets.Scripts.Craft;

namespace Assets.Scripts.UI
{
    public class CraftableItemSubcomponent : MonoBehaviour
    {
        public Image Sprite, Rarity;

        public TextMeshProUGUI Name;

        public Button Button;

        public CraftRecipe CraftRecipe;
    }
}