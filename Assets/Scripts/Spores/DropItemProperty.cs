using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// properties of a dropped item spore

public class DropItemProperty : MonoBehaviour
{
    public IngredientType type;

    public float speed = 5.0f; 
    private GameObject target; 
    
    // Start is called before the first frame update
    void Start()
    {   
        
        GameObject targetParent = GameObject.FindWithTag("Player");
        
        Transform child = targetParent.transform.GetChild(0);

        if (child != null)
        {
            target = child.gameObject;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (target != null )
        {
            // Move towards the target
            transform.position = Vector3.MoveTowards(transform.position, target.transform.position, speed * Time.deltaTime);
            
            //if (Vector3.Distance(gameObject.transform.position, target.transform.position) < 0.1f) {
            //    InventoryManager inventoryManager = target.GetComponent<InventoryManager>();
            //    Inventory inventory = inventoryManager.inventory;
            //    inventory.AddIngredient(type, 1);
            //    Destroy(gameObject);
            //}
        }
    }
}
