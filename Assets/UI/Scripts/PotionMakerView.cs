using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ExtremeExperiments;

public class PotionMakerView : MonoBehaviour
{
    public IngredientDisplayData ingredientDisplayData;
    public Sprite[] checks;

    private GameHUD gameHUD;

    private Slider progressSlider;
    private float initProgress = 0f;
    private TMP_Text potionName;

    private void Start()
    {
        Transform prog = transform.Find("Active/Confirm/Progress");
        if (prog != null)
        {
            progressSlider = prog.GetComponent<Slider>();
            progressSlider.value = initProgress;
        }
        potionName = transform.Find("Active/PotionName").GetComponent<TMP_Text>();
        gameHUD = GameObject.Find("Canvas/GameHUD").GetComponent<GameHUD>();

        StartCoroutine(doLateStart());
    }

    private void OnEnable()
    {
        if (progressSlider != null)
        {
            progressSlider.value = initProgress;
        }
    }

    private void setLeftRightKeyHint()
    {
        Transform leftKey = transform.Find("Active/LeftKey");
        Transform rightKey = transform.Find("Active/RightKey");
        InputController inputCtl = InputController.GetInstance();
        if (inputCtl != null)
        {
            KeyCode leftKeyCode = inputCtl.GetInputActionKeyCode(InputAction.UI_SELECT_LEFT);
            KeyCode rightKeyCode = inputCtl.GetInputActionKeyCode(InputAction.UI_SELECT_RIGHT);
            leftKey.GetComponent<TMP_Text>().text = $"Left: {gameHUD.keyColorTag}{leftKeyCode.ToString()}{gameHUD.keyColorTagClose}";
            rightKey.GetComponent<TMP_Text>().text = $"Right: {gameHUD.keyColorTag}{rightKeyCode.ToString()}{gameHUD.keyColorTagClose}";
        }
    }

    public void SetProgress(float value)
    {
        progressSlider.value = Mathf.Clamp(value, initProgress, 1.0f);
    }

    public void CompletePotionMaking()
    {
        Debug.Log("Potion Complete !");
        SetProgress(initProgress);
    }

    public void SetPreview(PotionData potionData, Inventory inventory)
    {
        potionName.text = inventory.potions.ContainsKey(potionData.type) ? DisplayDatabase.GetPotionNameDisplay(potionData.type) : "???";
        Transform itemParent = transform.Find("Active/Items");
        int i = 0;
        foreach (Ingredient ing in potionData.ingredients)
        {
            for (int j = 0; j < ing.count; j++)
            {
                Transform item = itemParent.GetChild(j+i);
                Transform check = item.Find("Check");
                item.GetComponent<Image>().sprite = ingredientDisplayData.GetSprite(ing.type);
                item.gameObject.SetActive(true);
                check.GetComponent<Image>().sprite = checks[inventory.IsIngredientAvailable(ing.type, j+1) ? 0 : 1];
            }
            i += ing.count;
        }
        while(i < itemParent.childCount)
        {
            Transform item = itemParent.GetChild(i);
            item.gameObject.SetActive(false);
            i++;
        }
    }

    private IEnumerator doLateStart()
    {
        yield return null;
        setLeftRightKeyHint();
    }


}
