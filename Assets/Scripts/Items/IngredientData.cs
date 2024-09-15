using UnityEngine;

[CreateAssetMenu(fileName="newIngredientDataBase", menuName ="ItemData/IngredientDataBase")]
public class IngredientData : ScriptableObject
{
    public IngredientType[] ingredientTypes;
    public Sprite[] ingredientSprites;
}
