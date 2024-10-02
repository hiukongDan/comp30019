using ExtremeExperiments;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    public GameObject slotPref;
    public GameHudDisplayData hudDisplayData;
    public IngredientDisplayData ingredientDisplayData;

    private InventoryManager inventoryManager;
    private Controller controller;
    private InputController inputController;

    private RectTransform m_gridLayoutGroup;
    private Transform m_active;

    private int currentSelection = 0;

    void Start()
    {
        m_gridLayoutGroup = transform.Find("Active/Scroll View/Viewport/Content").GetComponent<RectTransform>();
        m_active = transform.Find("Active");

        inventoryManager = FindFirstObjectByType<InventoryManager>();
        inventoryManager.inventory.inventoryChangeEvent.AddListener(onInventoryChange);

        controller = FindFirstObjectByType<Controller>();
        controller.openInventoryEvent.AddListener(onOpenInventory);

        inputController = InputController.GetInstance();

        onInventoryChange();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            onInventoryChange();
        }
    }

    void onOpenInventory()
    {
        inputController.OnSwitchInputLayer(InputController.InputLayerType.INVENTORY_LAYER);
        m_active.gameObject.SetActive(true);
    }

    void onInventoryChange()
    {
        Inventory inv = inventoryManager.inventory;
        int i;
        if (inv.potions.Count + inv.ingredients.Count > m_gridLayoutGroup.transform.childCount)
        {
            // spawn more items slot
            for (i = m_gridLayoutGroup.childCount; i < inv.potions.Count + inv.ingredients.Count; i++)
            {
                createNewSlot();
            }
        }

        // refresh item view
        for (i = 0; i < inv.potions.Count; i++)
        {
            KeyValuePair<PotionType, int> kp = inv.potions.ElementAt(i);
            m_gridLayoutGroup.GetChild(i).Find("Item").GetComponent<Image>().sprite = hudDisplayData.GetPotionSprite(kp.Key);
        }
        for (; i< inv.potions.Count + inv.ingredients.Count; i++)
        {
            KeyValuePair<IngredientType, int> kp = inv.ingredients.ElementAt(i-inv.potions.Count);
            m_gridLayoutGroup.GetChild(i).Find("Item").GetComponent<Image>().sprite = ingredientDisplayData.GetSprite(kp.Key);
        }

        updateDescription();
    }

    void updateDescription()
    {
        Inventory inv = inventoryManager.inventory;
        // current selection
        if (currentSelection >= 0 && currentSelection < m_gridLayoutGroup.childCount)
        {
            Transform desc = transform.Find("Active/Description");
            TMP_Text title = desc.Find("Title").GetComponent<TMP_Text>();
            TMP_Text text = desc.Find("Text").GetComponent<TMP_Text>();
            TMP_Text amount = desc.Find("Amount").GetComponent<TMP_Text>();
            // current selection is potion
            if (currentSelection < inv.potions.Count)
            {
                title.text = DisplayDatabase.GetPotionNameDisplay(inv.potions.ElementAt(currentSelection).Key);
                text.text = DisplayDatabase.GetPotionDescriptionDisplay(inv.potions.ElementAt(currentSelection).Key);
                amount.text = $"Own: {inv.potions.ElementAt(currentSelection).Value}";
            }

            // current selection is spore
            else if (currentSelection < inv.potions.Count + inv.ingredients.Count)
            {
                int selectedIng = currentSelection - inv.potions.Count;
                title.text = DisplayDatabase.GetIngredientNameDisplay(inv.ingredients.ElementAt(selectedIng).Key);
                text.text = DisplayDatabase.GetIngredientDescriptionDisplay(inv.ingredients.ElementAt(selectedIng).Key);
                amount.text = $"Own: {inv.ingredients.ElementAt(selectedIng).Value}";
            }
        }
    }

    GameObject createNewSlot()
    {
        GameObject slot = Instantiate(slotPref);
        int index = m_gridLayoutGroup.childCount;
        slot.name = $"InventorySlot ({index})";
        slot.GetComponent<RectTransform>().SetParent(m_gridLayoutGroup);
        slot.transform.Find("Button").GetComponent<Button>().onClick.AddListener(() => onInventorySlotClick(index));
        return slot;
    }

    void onInventorySlotClick(int index)
    {
        currentSelection = index;
        updateDescription();
    }

    public void OnCloseInventory()
    {
        m_active.gameObject.SetActive(false);   
        inputController.OnSwitchInputLayer(InputController.InputLayerType.PLAY_LAYER);
    }
}
