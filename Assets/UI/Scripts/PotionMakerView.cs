using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PotionMakerView : MonoBehaviour
{
    private Slider progressSlider;
    private float initProgress = 0f;

    private void Start()
    {
        Transform prog = transform.Find("Active/Confirm/Progress");
        if (prog != null)
        {
            progressSlider = prog.GetComponent<Slider>();
            progressSlider.value = initProgress;
        }
    }

    private void OnEnable()
    {
        if (progressSlider != null)
        {
            progressSlider.value = initProgress;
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


}
