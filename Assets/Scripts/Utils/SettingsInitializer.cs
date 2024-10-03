using System.Collections;
using System.Collections.Generic;
using UnityEditor.UI;
using UnityEngine;

public class SettingsInitializer : MonoBehaviour
{
    public CameraSettings cameraSettings;
    public GraphicsSettings graphicsSettings;
    public ControllerSettings controllerSettings;
    public SoundSettings soundSettings;

    private void Awake()
    {
        SettingsInitializer[] objs = FindObjectsOfType<SettingsInitializer>();
        if (objs.Length > 1)
        {
            DestroyImmediate(gameObject);
        }
        else
        {
            // preseve input controller on scene loading
            DontDestroyOnLoad(gameObject);
        }
    }

    void Start()
    {
        StartCoroutine(doLateStart());
    }

    IEnumerator doLateStart()
    {
        yield return null;

        if (graphicsSettings != null)
        {
            graphicsSettings.OnSetBrightness(graphicsSettings.brightness);
            graphicsSettings.OnSetVSync(graphicsSettings.isVSyncOn);
            graphicsSettings.OnSetFramerate(graphicsSettings.targetFrameRate);
            graphicsSettings.OnSetGraphicsTier(graphicsSettings.tier);
        }
        if (controllerSettings != null)
        {
            InputController.GetInstance().OnSwitchProfile(controllerSettings.inputProfileType);
        }
        if (soundSettings != null)
        {
            soundSettings.OnChangeMasterVolume(soundSettings.masterVolume);
            soundSettings.OnChangeSfxVolume(soundSettings.sfxVolume);
            soundSettings.OnChangeBgmVolume(soundSettings.bgmVolume);
            soundSettings.OnChangeDialogueVolume(soundSettings.dialogueVolume);
        }
    }
}
