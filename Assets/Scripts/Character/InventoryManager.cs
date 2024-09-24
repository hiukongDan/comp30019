using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{

    public Inventory inventory;

    [Header("Debug")]
    public bool isDebug;
    public int ingredientCount;

    // Start is called before the first frame update
    void Start()
    {
        if (isDebug)
        {
            for (int i = 0; i < (int)IngredientType.TOTAL_INGREDIENT; i++)
            {
                inventory.AddIngredient((IngredientType)i, ingredientCount);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    
}
