using System.Collections;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.SceneManagement;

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
        SceneManager.activeSceneChanged += onSceneChange;
    }

    private void onSceneChange(Scene prev, Scene next)
    {
        string levelName = next.name;

        if (levelName.StartsWith("level"))
        {
            // get level number from level name: e.g. level1_probuilder
            int ll = "level".Length;
            int level = int.Parse(levelName.Substring(ll, 1));

            // store bigger level integer
            if (PlayerPrefs.HasKey("Level"))
            {
                if (PlayerPrefs.GetInt("Level") < level)
                {
                    PlayerPrefs.SetInt("Level", level);
                }
            }
            else
            {
                PlayerPrefs.SetInt("Level", level);
            }
        }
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
