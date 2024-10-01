using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameHUDView : MonoBehaviour
{
    private InventoryManager inventoryManager;
    private Controller controller;
    private PotionController potionController;

    private int currentSelect;
    private Transform m_potion;
    private Transform m_spore;
    void Start()
    {
        m_potion = transform.Find("Item/Potion");
        m_spore = transform.Find("Item/Spore");

        inventoryManager = FindFirstObjectByType<InventoryManager>();
        inventoryManager.inventoryChangeEvent.AddListener(OnUpdateInventory);
        controller = FindFirstObjectByType<Controller>();
        controller.changeSporeEvent.AddListener(OnSelectSpore);
        potionController = FindFirstObjectByType<PotionController>();
        potionController.consumePotionEvent.AddListener(OnConsumePotion);
        potionController.selectPotionEvent.AddListener(OnSelectPotion);
        potionController.tryUsingPotionFailEvent.AddListener(OnTryUsingPotionFail);

    }

    void OnUpdateInventory()
    {

    }

    void OnConsumePotion()
    {
        
    }

    void OnTryUsingPotionFail()
    {

    }

    void OnSelectPotion()
    {

    }

    void OnSelectSpore()
    {

    }
}
