using ExtremeExperiments;
using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName ="newInventory", menuName ="ItemData/Inventory")]
public class Inventory : ScriptableObject
{
    public Dictionary<PotionType, int> potions = new Dictionary<PotionType, int>();
    public Dictionary<IngredientType, int> ingredients = new Dictionary<IngredientType, int>();

    public UnityEvent inventoryChangeEvent;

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
        inventoryChangeEvent.Invoke();
    }

    public void AddPotion(PotionType potionType, int count)
    {
        if (!potions.TryAdd(potionType, count))
        {
            potions[potionType] += count;
        }
        inventoryChangeEvent.Invoke();
    }

    public void ConsumeIngredient(IngredientType ingredientType, int amount)
    {
        if (IsIngredientAvailable(ingredientType, amount))
        {
            ingredients[ingredientType] -= amount;
            inventoryChangeEvent.Invoke();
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
            AddPotion(data.type, amount);
            inventoryChangeEvent.Invoke();
            return true;
        }
        else
        {
            return false;
        }
    }

    public void ConsumePotion(PotionType potionType, int amount)
    {
        if (IsPotionAvailable(potionType, amount))
        {
            potions[potionType] -= amount;
            inventoryChangeEvent.Invoke();
        }
    }

    public bool IsIngredientAvailable(IngredientType ingredient, int amount)
    {
        return (ingredients.ContainsKey(ingredient) && ingredients[ingredient] >= amount);
    }

    public bool IsIngredientAvailable(PotionData data, int amount)
    {
        foreach (Ingredient ing in data.ingredients)
        {
            if (!IsIngredientAvailable(ing.type, amount * ing.count))
            {
                return false;
            }
        }
        return true;
    }

    public bool IsPotionAvailable(PotionType potionType, int amount)
    {
        if (potions.ContainsKey(potionType) && potions[potionType] >= amount)
        {
            return true;
        }
        return false;
    }
}
