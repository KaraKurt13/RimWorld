using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_CraftingStation : MonoBehaviour
{
    public Transform CraftableItemsContainer, Ingredients;

    public UI_CraftResult CraftResult;

    public UI_CraftableItemDescription CraftableItemDescription;

    public GameObject Recipe;

    public GameObject CraftableItemPrefab, IngredientPrefab;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            HideCraftingStationInterface();
        }
    }

    private void HideCraftingStationInterface()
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
    }

    public void DisplayCraftableStationInterface(CraftingStation craftStation)
    {
        DisplayCraftableItems(craftStation.CraftableItems);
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
            settings.Button.onClick.AddListener(() => DisplayRecipe(cItem));
        }
    }

    public void DisplayRecipe(ItemTypeEnum itemType)
    {
        UnityHelper.DestroyAllChildren(Ingredients);

        var item = DataLibrary.Items[itemType];

        foreach (var ingredient in item.CraftRecipe.Ingredients)
        {
            var settings = Instantiate(IngredientPrefab, Ingredients).GetComponent<UI_CraftIngridient>();
            settings.Sprite.sprite = DataLibrary.Items[ingredient.Item].Sprite;
            settings.Amount.text = ingredient.Amount.ToString();
        }

        CraftResult.Sprite.sprite = item.Sprite;
        CraftResult.Amount.text = "1";

        Recipe.SetActive(true);
        CraftableItemDescription.DisplayItemDescription(itemType);
    }
}