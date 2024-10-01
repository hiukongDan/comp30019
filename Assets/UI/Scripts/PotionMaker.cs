using ExtremeExperiments;
using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public class PotionMaker : MonoBehaviour
{
    private PotionMakerView potionMakerView;

    private Button confirmBtn;

    public float potionMakingSpeed = 1f;

    public Inventory inventory;

    private Dictionary<PotionType, PotionData> potionData;

    private float progress = 0;

    public bool isMakingPotion { get; private set; } = false;

    private PotionType currentSelectPotion;


    private static Dictionary<EventTriggerType, string> eventRegisters = new Dictionary<EventTriggerType, string>
    {
        {EventTriggerType.PointerDown, "OnMakingPotion" },
        {EventTriggerType.PointerUp, "OnCancelMakingPotion" },
        {EventTriggerType.PointerEnter, "OnConfirmEnter" },
        {EventTriggerType.PointerExit, "OnConfirmExit" },
    };

    private void Start()
    {
        // potion data
        potionData = new Dictionary<PotionType, PotionData>();
        for (int i = 0; i < (int)PotionType.TOTAL_POTION_NUM; i++)
        {
            potionData.Add((PotionType)i, new PotionData((PotionType)i));
        }

        // buttons
        potionMakerView = GetComponent<PotionMakerView>();
        confirmBtn = transform.Find("Active/Confirm")?.GetComponent<Button>();

        Transform button = transform.Find("Active/Confirm");
        if (button != null)
        {
            EventTrigger et = button.GetComponent<EventTrigger>();
            if (et != null)
            {
                foreach(KeyValuePair<EventTriggerType, string> kv in eventRegisters)
                {
                    EventTrigger.Entry entry = new EventTrigger.Entry();
                    entry.eventID = kv.Key;
                    entry.callback.AddListener((data) => { SendMessage(kv.Value); });
                    et.triggers.Add(entry);
                }
            }
        }
    }

    private void OnEnable()
    {
        isMakingPotion = false;
        progress = 0;
    }

    public void OnConfirmEnter()
    {
        // EventSystem.current.SetSelectedGameObject(confirmBtn.gameObject);
    }

    public void OnConfirmExit()
    {
        EventSystem.current.SetSelectedGameObject(null);
    }

    public void OnMakingPotion()
    {
        //Debug.Log("Making Potion...");
        if (!isMakingPotion && inventory.IsIngredientAvailable(potionData[currentSelectPotion], 1))
        {
            isMakingPotion = true;
            StartCoroutine("makingPotion");
        } else
        {
            StopCoroutine("showIngredientNonSufficient");
            StartCoroutine("showIngredientNonSufficient");
        }
    }

    public void OnCancelMakingPotion()
    {
        //Debug.Log("Cancel making potion...");
        StopCoroutine("makingPotion");
        isMakingPotion = false;
        progress = 0;
        potionMakerView.SetProgress(0);
    }

    private IEnumerator makingPotion()
    {
        float viewProgress;
        isMakingPotion = true;
        while(progress < 1.0f)
        {
            progress += Time.deltaTime * potionMakingSpeed;
            viewProgress = Mathf.SmoothStep(0, 1, progress);
            potionMakerView.SetProgress(viewProgress);

            yield return null;
        }
        inventory.MakePotion(potionData[currentSelectPotion], 1);
        potionMakerView.CompletePotionMaking();
        potionMakerView.SetPreview(potionData[currentSelectPotion], inventory);
        isMakingPotion = false;
        progress = 0;
    }

    private IEnumerator showIngredientNonSufficient()
    {
        Image confirmImg = transform.Find("Active/Confirm").GetComponent<Image>();
        Color nonSufficientColor = new Color(0.3f, 0.38f, 0.38f);
        int times = 2;
        WaitForSeconds interval = new WaitForSeconds(0.1f);
        for (int i = 0; i < times; i++)
        {
            confirmImg.color = nonSufficientColor;
            yield return interval;
            confirmImg.color = Color.white;
            yield return interval;
        }
    }

    public void OnSelectPotion(PotionType potionType)
    {
        currentSelectPotion = potionType;
        potionMakerView.SetPreview(potionData[potionType], inventory);
    }

}
