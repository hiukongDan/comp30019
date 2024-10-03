using UnityEngine;
using UnityEngine.UI;

public class SoundSettingsTab : MonoBehaviour
{
    public SoundSettings soundSettings;

    public void OnEnable()
    {
        if (soundSettings != null)
        {
            Slider master = transform.Find("Master/Slider").GetComponent<Slider>();
            Slider sfx = transform.Find("SFX/Slider").GetComponent<Slider>();
            Slider bgm = transform.Find("BGM/Slider").GetComponent<Slider>();
            Slider dialogue = transform.Find("Dialogue/Slider").GetComponent<Slider>();

            if (soundSettings != null)
            {
                master.value = soundSettings.masterVolume;
                sfx.value = soundSettings.sfxVolume;
                bgm.value = soundSettings.bgmVolume;
                dialogue.value = soundSettings.dialogueVolume;
            }
        }    
    }

    public void OnChangeMasterVolume(Slider slider)
    {
        if (soundSettings != null)
        {
            soundSettings.OnChangeMasterVolume(slider.value);
        }
    }

    public void OnChangeSFXVolume(Slider slider)
    {
        if (soundSettings != null)
        {
            soundSettings.OnChangeSfxVolume(slider.value);
        }
    }

    public void OnChangeBGMVolume(Slider slider)
    {
        if (soundSettings != null)
        {
            soundSettings.OnChangeBgmVolume(slider.value);
        }
    }

    public void OnChangeDialogueVolume(Slider slider)
    {
        if (soundSettings != null)
        {
            soundSettings.OnChangeDialogueVolume(slider.value);
        }
    }

}
