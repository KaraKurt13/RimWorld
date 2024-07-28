using Assets.Scripts.Craft;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CraftingSystem
{
    public Engine Engine;

    public Player Player;

    public CraftingSystem(Engine engine, Player player)
    {
        Engine = engine;
        Player = player;
    }

    public void CraftItem(CraftRecipe recipe)
    {
        var playerInventory = Player.Inventory;
        if (!playerInventory.ItemCanBeAdded(recipe.Result.Item)) return;

        var ingredients = recipe.Ingredients;
        foreach (var ingredient in ingredients)
        {
            playerInventory.Remove(ingredient.Item, ingredient.Amount);
        }

        var result = recipe.Result;
        playerInventory.Add(result.Item, result.Amount);
        Engine.InterfaceController.NotifyChange();
    }

    public bool CraftIsPossible(CraftRecipe recipe)
    {
        var ingredients = recipe.Ingredients;
        
        foreach (var ingredient in ingredients)
        {
            if (!PlayerHasRequiredIngredient(ingredient)) return false;
        }
        
        return true;
    }

    public IEnumerable<ItemTypeEnum> GetMissingCraftIngredients(ItemTypeEnum item)
    {
        var ingredients = DataLibrary.Items[item].CraftRecipe.Ingredients;

        foreach (var ingredient in ingredients)
        {
            if (!PlayerHasRequiredIngredient(ingredient)) yield return ingredient.Item;
        }
    }

    public bool PlayerHasRequiredIngredient(CraftIngredient ingredient)
    {
        var playerInventory = Player.Inventory;
        var ingredientType = ingredient.Item;

        if (!playerInventory.Container.ContainsKey(ingredientType) || playerInventory.Container[ingredientType] < ingredient.Amount) return false;

        return true;
    }
}
