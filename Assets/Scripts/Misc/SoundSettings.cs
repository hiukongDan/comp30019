using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="newSoundSettings", menuName ="ConfigData/SoundSettings")]
public class SoundSettings : ScriptableObject
{
    [Range(0, 1)]
    public float masterVolume;
    [Range(0, 1)]
    public float sfxVolume;
    [Range(0, 1)]
    public float bgmVolume;
    [Range(0, 1)]
    public float dialogueVolume;

    public void OnChangeMasterVolume(float value)
    {
        masterVolume = value;
        AudioListener.volume = masterVolume;
    }

    public void OnChangeSfxVolume(float value)
    {
        sfxVolume = value;
        Controller controller = FindFirstObjectByType<Controller>();
        if (controller != null)
        {
            controller.audioSource.volume = sfxVolume;
            controller.sporeAudioSource.volume = sfxVolume;
        }
    }

    public void OnChangeBgmVolume(float value)
    {
        bgmVolume = value;
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.musicSource.volume = bgmVolume;
        }
    }

    public void OnChangeDialogueVolume(float value)
    {
        dialogueVolume = value;
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.dialogSource.volume = dialogueVolume;
        }
    }
}
