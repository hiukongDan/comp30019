using ExtremeExperiments;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameHUDView : MonoBehaviour
{
    public GameHudDisplayData displayData;

    private InventoryManager inventoryManager;
    private Controller controller;
    private PotionController potionController;

    private int currentSelect;
    private Transform m_potion;
    private Transform m_spore;
    private Transform m_hp;
    void Start()
    {
        m_potion = transform.Find("Item/Potion");
        m_spore = transform.Find("Item/Spore");
        m_hp = transform.Find("HP");

        inventoryManager = FindFirstObjectByType<InventoryManager>();
        inventoryManager.inventory.inventoryChangeEvent.AddListener(updatePotionDisplay);

        controller = FindFirstObjectByType<Controller>();
        controller.changeSporeEvent.AddListener(updateSporeDisplay);
        controller.hpChangeEvent.AddListener(updateHpDisplay);

        potionController = FindFirstObjectByType<PotionController>();
        potionController.selectPotionEvent.AddListener(updatePotionDisplay);
        potionController.tryUsingPotionFailEvent.AddListener(onTryUsingPotionFail);
    }


    void onTryUsingPotionFail()
    {
        StopCoroutine("doDisplayPotionUnusable");
        StartCoroutine(doDisplayPotionUnusable());
    }

    void updateSporeDisplay()
    {
        Transform name = m_spore.Find("Name");
        Transform icon = m_spore.Find("IconBg/Icon");
        if ((int)controller.sporeType >= 0 && (int)controller.sporeType < (int)MushroomStatus.TOTAL)
        {
            name.GetComponent<TMP_Text>().text = DisplayDatabase.GetMushroomStatusDisplay(controller.sporeType);
            icon.gameObject.SetActive(true);
            icon.GetComponent<Image>().sprite = displayData.GetSporeSprite(controller.sporeType);
        }
        else
        {
            name.GetComponent<TMP_Text>().text = "";
            icon.gameObject.SetActive(false);
        }
    }

    void updatePotionDisplay()
    {
        Transform name = m_potion.Find("Name");
        Transform icon = m_potion.Find("IconBg/Icon");
        Transform amount = m_potion.Find("IconBg/Amount");
        int i = (int)potionController.currentSelection;
        if (i >= 0 && i < (int)inventoryManager.inventory.potions.Count)
        {
            KeyValuePair<PotionType, int> potionData = inventoryManager.inventory.potions.ElementAt(i);
            name.GetComponent<TMP_Text>().text = DisplayDatabase.GetPotionNameDisplay(potionData.Key);
            icon.gameObject.SetActive(true);
            icon.GetComponent<Image>().sprite = displayData.GetPotionSprite(potionData.Key);
            amount.GetComponent<TMP_Text>().text = potionData.Value.ToString();
        } else
        {
            name.GetComponent<TMP_Text>().text = "";
            icon.gameObject.SetActive(false);
            amount.GetComponent<TMP_Text>().text = "";
        }
    }

    void updateHpDisplay()
    {
        Transform hs = m_hp.Find("Hearts");
        int i;
        int cc = hs.childCount;
        for (i = 0; i<cc && i<controller.HP; i++)
        {
            Image img = hs.GetChild(i).GetComponent<Image>();
            img.sprite = displayData.hearts[0];    // full heart
            img.fillAmount = controller.HP - i < 1 ? controller.HP - i : 1;
        }
        for (; i<cc;i++)
        {
            Image img = hs.GetChild(i).GetComponent<Image>();
            img.sprite = displayData.hearts[0];
            img.fillAmount = 0;     // empty heart
        }
    }

    IEnumerator doDisplayPotionUnusable()
    {
        Image img = m_potion.Find("IconBg").GetComponent<Image>();
        Color color = img.color;
        color.a = 0;
        int times = 2;
        WaitForSeconds interval = new WaitForSeconds(0.1f);
        for (int i = 0; i < times; i++)
        {
            img.color = color;
            yield return interval;
            img.color = Color.white;
            yield return interval;
        }
        yield return null;
    }

}
