using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Assets.Scripts.Objects.Properties;
using UnityEngine.UI;
using Assets.Scripts.Craft;
using Unity.Burst.CompilerServices;

namespace Assets.Scripts.UI
{
    public class CraftingStationComponent : ComponentBase
    {
        public Transform CraftableItems;

        public GameObject CraftableItemPrefab;
        
        // ADD UPDATE ON ITEMS CONTAINERS UPDATE
        protected override void Draw()
        {
            var craftingStation = Engine.Player.InteractedThing.Property as CraftingStation;
            foreach (var cItem in craftingStation.CraftableItems)
            {
                var settings = Instantiate(CraftableItemPrefab, CraftableItems).GetComponent<CraftableItemSubcomponent>();
                var item = DataLibrary.Items[cItem];
                settings.Sprite.sprite = item.Sprite;
                settings.Rarity.color = Constants.RarityColors[item.Rarity];
                settings.Name.text = item.Name;
                settings.CraftRecipe = item.CraftRecipe;
                settings.Button.onClick.AddListener(() => DrawRecipe(settings.CraftRecipe));
                settings.GetComponent<Image>().color = Engine.Player.CraftingSystem.CraftIsPossible(settings.CraftRecipe) ? Color.green : Color.red;
            }

            gameObject.SetActive(true);
        }

        protected override void Refresh()
        {

        }

        protected override void Undraw()
        {
            gameObject.SetActive(false);
            foreach (Transform item in CraftableItems)
            {
                Destroy(item.gameObject);
            }

            UndrawDescription();
            UndrawRecipe();
        }


        public TextMeshProUGUI ResultAmount;
        public Image ResultSprite, ResultRarity;

        public GameObject IngredientPrefab;
        public Transform Ingredients;

        public Button CreateButton;

        public GameObject RecipeContainer;

        public void DrawRecipe(CraftRecipe recipe)
        {
            UndrawRecipe();
            foreach (var ingredient in recipe.Ingredients)
            {
                var settings = Instantiate(IngredientPrefab, Ingredients).GetComponent<CraftIngredientSubcomponent>();
                settings.Sprite.sprite = DataLibrary.Items[ingredient.Item].Sprite;
                settings.Rarity.color = Constants.RarityColors[DataLibrary.Items[ingredient.Item].Rarity];
                settings.Amount.text = ingredient.Amount.ToString();
                settings.CraftIngredient = ingredient;
                settings.GetComponent<Image>().color = Engine.Player.CraftingSystem.PlayerHasRequiredIngredient(ingredient) ? Color.green : Color.red;
            }

            var craftResult = recipe.Result;
            var item = DataLibrary.Items[craftResult.Item];

            ResultSprite.sprite = item.Sprite;
            ResultRarity.color = Constants.RarityColors[item.Rarity];
            ResultAmount.text = craftResult.Amount.ToString();

            RecipeContainer.SetActive(true);
            DrawDescription(item);

            CreateButton.onClick.AddListener(() => Engine.Player.CraftingSystem.CraftItem(item.CraftRecipe));
            CreateButton.enabled = Engine.Player.CraftingSystem.CraftIsPossible(item.CraftRecipe) ? true : false;
            CreateButton.gameObject.SetActive(true);
        }

        private void UndrawRecipe()
        {
            foreach (Transform ingredient in Ingredients)
            {
                Destroy(ingredient.gameObject);
            }

            RecipeContainer.SetActive(false);
            CreateButton.onClick.RemoveAllListeners();
            CreateButton.gameObject.SetActive(false);
        }

        public TextMeshProUGUI ItemName, DescriptionText;

        public GameObject DescriptionContainer;

        private void DrawDescription(Item item)
        {
            ItemName.text = item.Name;
            DescriptionText.text = item.Description;
            DescriptionContainer.SetActive(true);
        }

        private void UndrawDescription()
        {
            ItemName.text = string.Empty;
            DescriptionText.text = string.Empty;
            DescriptionContainer.SetActive(false);
        }
    }
}