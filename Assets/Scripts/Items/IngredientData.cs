using System;
using UnityEngine;

[CreateAssetMenu(fileName="newIngredientDataBase", menuName ="ItemData/IngredientDataBase")]
public class IngredientData : ScriptableObject
{
    public IngredientElement[] ingredients;

    [Serializable]
    public struct IngredientElement
    {
        public IngredientType type;
        public Sprite sprite;
    }

}
