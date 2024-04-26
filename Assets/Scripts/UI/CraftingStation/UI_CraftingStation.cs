using Assets.Scripts.Craft;
using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class UI_CraftingStation : MonoBehaviour
{
    public Engine Engine;

    public Transform CraftableItemsContainer, Ingredients;

    public UI_CraftResult CraftResult;

    public UI_CraftableItemDescription CraftableItemDescription;

    public Button CreateButton;

    public GameObject Recipe;

    public GameObject CraftableItemPrefab, IngredientPrefab;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            HideCraftingStationInterface();
        }
    }

    public void HideCraftingStationInterface()
    {
        this.gameObject.SetActive(false);

        foreach (Transform item in CraftableItemsContainer.transform)
        {
            Destroy(item.gameObject);
        }

        foreach (Transform ingredient  in Ingredients.transform)
        {
            Destroy(ingredient.gameObject);
        }

        Recipe.SetActive(false);
        CraftableItemDescription.ClearItemDescription();
        CreateButton.gameObject.SetActive(false);
        CreateButton.onClick.RemoveAllListeners();
        EventManager.UIEvent.StorageChanged.RemoveListener(UpdateCraftingStation);
    }

    public void DisplayCraftableStationInterface(CraftingStation craftStation)
    {
        DisplayCraftableItems(craftStation.CraftableItems);
        EventManager.UIEvent.StorageChanged.AddListener(UpdateCraftingStation);
        this.gameObject.SetActive(true);
    }

    public void DisplayCraftableItems(List<ItemTypeEnum> craftableItems)
    {
        UnityHelper.DestroyAllChildren(CraftableItemsContainer);

        foreach (var cItem in craftableItems)
        {
            var settings = Instantiate(CraftableItemPrefab, CraftableItemsContainer).GetComponent<UI_CraftableItem>();
            var item = DataLibrary.Items[cItem];
            settings.Image.sprite = item.Sprite;
            settings.Name.text = item.Name;
            settings.CraftRecipe = item.CraftRecipe;
            settings.Button.onClick.AddListener(() => DisplayRecipe(settings.CraftRecipe));
            settings.GetComponent<Image>().color = Engine.Player.CraftingSystem.CraftIsPossible(settings.CraftRecipe) ? Color.green : Color.red;
        }
    }

    public void DisplayRecipe(CraftRecipe recipe)
    {
        UnityHelper.DestroyAllChildren(Ingredients);

        foreach (var ingredient in recipe.Ingredients)
        {
            var settings = Instantiate(IngredientPrefab, Ingredients).GetComponent<UI_CraftIngridient>();
            settings.Sprite.sprite = DataLibrary.Items[ingredient.Item].Sprite;
            settings.Amount.text = ingredient.Amount.ToString();
            settings.CraftIngredient = ingredient;
            settings.GetComponent<Image>().color = Engine.Player.CraftingSystem.PlayerHasRequiredIngredient(ingredient) ? Color.green : Color.red;
        }

        var craftResult = recipe.Result;
        var item = DataLibrary.Items[craftResult.Item];
        
        CraftResult.Sprite.sprite = item.Sprite;
        CraftResult.Amount.text = craftResult.Amount.ToString();

        Recipe.SetActive(true);
        CraftableItemDescription.DisplayItemDescription(item.Type);

        CreateButton.onClick.AddListener(() => Engine.Player.CraftingSystem.CraftItem(item.CraftRecipe));
        CreateButton.enabled = Engine.Player.CraftingSystem.CraftIsPossible(item.CraftRecipe) ? true : false;
        CreateButton.gameObject.SetActive(true);
    }

    private void UpdateCraftingStation()
    {
        foreach (Transform craftableItem in CraftableItemsContainer.transform)
        {
            var settings = craftableItem.GetComponent<UI_CraftableItem>();
            settings.GetComponent<Image>().color = Engine.Player.CraftingSystem.CraftIsPossible(settings.CraftRecipe) ? Color.green : Color.red;
        }

        foreach (Transform ingredient in Ingredients)
        {
            var settings = ingredient.GetComponent<UI_CraftIngridient>();
            settings.GetComponent<Image>().color = Engine.Player.CraftingSystem.PlayerHasRequiredIngredient(settings.CraftIngredient) ? Color.green : Color.red;
        }
    }
}