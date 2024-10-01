using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class InventoryManager : MonoBehaviour
{
    public Inventory inventory;

    [Header("Debug")]
    public bool isDebug;
    public int ingredientCount;

    public UnityEvent inventoryChangeEvent;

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

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "item")
        {
            DropItemProperty item = other.GetComponent<DropItemProperty>();
            inventory.AddIngredient(item.type, 1);
            Destroy(other.gameObject);

            inventoryChangeEvent.Invoke();
        }
    }


}
