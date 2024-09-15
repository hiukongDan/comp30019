using System;

namespace ExtremeExperiments
{
    [Serializable]
    public class PotionData
    {
        public string potionType;
        public Ingredient[] ingredients;
    }

    [Serializable]
    public struct Ingredient
    {
        public string name;
        public int count;
    }
}