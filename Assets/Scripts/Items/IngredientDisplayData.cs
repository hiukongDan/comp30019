using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName="newIngredientDisplayData", menuName ="UIData/IngredientDisplayData")]
public class IngredientDisplayData : ScriptableObject
{
    public IngredientElement[] ingredients;

    private Dictionary<IngredientType, Sprite> ingredientSpriteDict;

    public void BuildDictionary()
    {
        if (ingredientSpriteDict == null)
        {
            ingredientSpriteDict = new Dictionary<IngredientType, Sprite>();
            for (int i = 0; i < ingredients.Length; i++)
            {
                ingredientSpriteDict.Add(ingredients[i].type, ingredients[i].sprite);
            }
        }
    }

    public Sprite GetSprite(IngredientType type)
    {
        if (ingredientSpriteDict == null)
        {
            BuildDictionary();
        }

        if (ingredientSpriteDict.ContainsKey(type))
        {
            return ingredientSpriteDict[type];
        }
        return null;
    }

    [Serializable]
    public struct IngredientElement
    {
        public IngredientType type;
        public Sprite sprite;
    }

}
