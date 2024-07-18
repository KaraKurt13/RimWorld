using Assets.Scripts.Craft;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
    public class CraftIngredientSubcomponent : MonoBehaviour
    {
        public Image Sprite, Rarity;

        public TextMeshProUGUI Amount;

        public CraftIngredient CraftIngredient;
    }
}