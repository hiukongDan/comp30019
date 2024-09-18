using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// initialize a drop item around the enemy


public class DropItem : MonoBehaviour
{   
    private static float dropRadius = 1.0f;
    public static void SetUpDropItem (Material m, GameObject mushroom, GameObject ItemSpore, IngredientType t) {

        float randomX = Random.Range(-dropRadius, dropRadius);
        float randomZ = Random.Range(-dropRadius, dropRadius);
        Vector3 loc = new Vector3(mushroom.transform.position.x + randomX, mushroom.transform.position.y, mushroom.transform.position.z + randomZ);

        GameObject drop_item = Instantiate(ItemSpore, loc, mushroom.transform.rotation);
        DropItemProperty property = drop_item.GetComponent<DropItemProperty>();
        property.type = t;
        drop_item.SetActive(false);
        drop_item.tag = "item";

        Renderer dropRenderer = drop_item.GetComponent<Renderer>();

        if (dropRenderer != null) {
            dropRenderer.material = m; 
        } 

        drop_item.SetActive(true);
    }
}
