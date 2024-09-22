using ExtremeExperiments;
using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="newInventory", menuName ="ItemData/Inventory")]
public class Inventory : ScriptableObject
{
    public Dictionary<PotionType, int> potions = new Dictionary<PotionType, int>();
    public Dictionary<IngredientType, int> ingredients = new Dictionary<IngredientType, int>();

    public void AddIngredient(IngredientType ingredientType, int count)
    {
        if (!ingredients.TryAdd(ingredientType, count))
        {
            ingredients[ingredientType] += count;
            foreach (KeyValuePair<IngredientType, int> ingredient in ingredients)
            {
                Debug.Log("Ingredient: " + ingredient.Key + ", Quantity: " + ingredient.Value);
            }
        }
    }

    public void AddPotion(PotionType potionType, int count)
    {
        if (!potions.TryAdd(potionType, count))
        {
            potions[potionType] += count;
        }
    }

    public void ConsumeIngredient(IngredientType ingredientType, int amount)
    {
        if (ingredients.TryAdd(ingredientType, amount))
        {
            if (ingredients[ingredientType] <= 0)
            {
                ingredients.Remove(ingredientType);
            }
        }
    }

    /// <summary>
    /// Return true if ingredients are successfully reduced from the inventory
    /// otherwise return false
    /// </summary>
    /// <returns></returns>
    public bool MakePotion(PotionData data, int amount)
    {
        if (IsIngredientAvailable(data, amount))
        {
            foreach (Ingredient ing in data.ingredients)
            {
                ingredients[ing.type] -= amount * ing.count;
                if (ingredients[ing.type] <= 0)
                {
                    ingredients.Remove(ing.type);
                }
            }
            return true;
        }
        else
        {
            return false;
        }
    }

    public void ConsumePotion(PotionType potionType, int amount)
    {
        if (potions.TryAdd(potionType, -amount))
        {
            if (potions[potionType] <= 0)
            {
                potions.Remove(potionType);
            }
        }
    }

    public bool IsIngredientAvailable(PotionData data, int amount)
    {
        foreach (Ingredient ing in data.ingredients)
        {
            if (!ingredients.ContainsKey(ing.type) || ingredients[ing.type] < amount * ing.count)
            {
                return false;
            }
        }
        return true;
    }
}
