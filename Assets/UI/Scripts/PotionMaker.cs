using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PotionMaker : MonoBehaviour
{
    // public PotionMakerView potionMakerView;

    public float potionMakingSpeed = 1f;

    private float progress = 0;

    public void OnStartMakingPotion()
    {
        progress = 0;
        // potionMakerView.SetProgress(0);
    }

    public void OnMakingPotion()
    {
        progress += Time.deltaTime * potionMakingSpeed;
        float viewProgress = Mathf.SmoothStep(0, 1, progress);
        // potionMakerView.SetProgress(viewProgress);
        if (progress >= 1.0f)   // complete
        {
            // potionMakerView.CompletePotionMaking();
        }
    }
}
