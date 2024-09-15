using System;
using UnityEngine;

namespace ExtremeExperiments
{
    [Serializable]
    public class PotionData
    {
        [SerializeField]
        private string potionType;
        public Ingredient[] ingredients;

        [NonSerialized]
        public PotionType type;

        public PotionData(PotionType type)
        {
            JsonUtility.FromJsonOverwrite(PotionRecipes.GetRecipe(type), this);
            this.type = type;
            for (int i = 0; i < ingredients.Length; i++)
            {
                ingredients[i].ConvertType();
            }
        }
    }

    [Serializable]
    public struct Ingredient
    {
        [SerializeField]
        private string name;
        public int count;

        [NonSerialized]
        public IngredientType type;

        public void ConvertType()
        {
            type = Enum.Parse<IngredientType>(name);
        }
    }
}