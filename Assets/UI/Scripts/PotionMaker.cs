using ExtremeExperiments;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PotionMaker : MonoBehaviour
{
    private PotionMakerView potionMakerView;

    private Button confirmBtn;

    public float potionMakingSpeed = 1f;

    public Inventory inventory;

    private Dictionary<PotionType, PotionData> potionData;

    private float progress = 0;

    private bool isMakingPotion = false;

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
        if (!isMakingPotion)
        {
            isMakingPotion = true;
            StartCoroutine("makingPotion");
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
        potionMakerView.CompletePotionMaking();
        isMakingPotion = false;
        progress = 0;
    }

    public void OnSelectPotion(PotionType potionType)
    {
        Debug.Log($"Select potion {potionType.ToString()}");
        potionMakerView.SetPreview(potionData[potionType], inventory);
    }

}
