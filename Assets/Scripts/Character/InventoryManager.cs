using ExtremeExperiments;
using System.Collections;
using System.Collections.Generic;
using TMPro.EditorUtilities;
using UnityEngine;
using UnityEngine.Events;

public class InventoryManager : MonoBehaviour
{
    public Inventory inventory;

    [Header("Debug")]
    public bool isDebug;
    public int ingredientCount;
    public int potionCount;

    // Start is called before the first frame update
    void Start()
    {
        if (isDebug)
        {
            for (int i = 0; i < (int)IngredientType.TOTAL_INGREDIENT; i++)
            {
                inventory.AddIngredient((IngredientType)i, ingredientCount);
            }
            for (int i = 0; i <= (int)PotionType.FEAR_POTION; i++)
            {
                inventory.AddPotion((PotionType)i, potionCount);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "item")
        {
            DropItemProperty item = other.GetComponent<DropItemProperty>();
            inventory.AddIngredient(item.type, 1);
            Destroy(other.gameObject);
        }
    }


}
