using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : CommandMenu
{
    public string startScene;
    public LevelSelectionMenu levelSelectionMenu;
    public SettingsMenu settingsMenu;



    protected new void OnEnable()
    {
        base.OnEnable();
        if (PlayerPrefs.HasKey("Level"))
        {
            int level = PlayerPrefs.GetInt("Level");
            transform.Find("Active/Buttons/Resume").GetComponent<Button>().interactable = true;
        } else
        {
            transform.Find("Active/Buttons/Resume").GetComponent<Button>().interactable = false;
        }
    }

    public void OnResumeEnter()
    {
        _updateHintMessage("RESUME");
    }

    public void OnResumeExit()
    {
        _updateHintMessage("");
    }

    public void OnResumePress()
    {
        //AudioManager.Instance.PlayButtonClickSound();  // 添加这行代码
        // resume game
        if (transform.Find("Active/Buttons/Resume").GetComponent<Button>().interactable)
        {
            if (PlayerPrefs.HasKey("Level"))
            {
                _updateHintMessage("Loading...");
                int level = PlayerPrefs.GetInt("Level");
                SceneManager.LoadSceneAsync($"level{level}_probulider");
                _updateInteractable("All", false);
                inputController.OnSwitchInputLayer(InputController.InputLayerType.PLAY_LAYER);
            }
        }
    }

    public void OnNewEnter()
    {
        _updateHintMessage("NEW GAME");
    }

    public void OnNewExit()
    {
        _updateHintMessage("");
    }

    public void OnNewPress()
    {
        //AudioManager.Instance.PlayButtonClickSound();  // 添加这行代码
        //_updateHintMessage("NEW Pressed");
        _updateHintMessage("Loading...");

        SceneManager.LoadSceneAsync(startScene);
        _updateInteractable("All", false);
        inputController.OnSwitchInputLayer(InputController.InputLayerType.PLAY_LAYER);
    }

    public void OnLevelSelectionEnter()
    {
        _updateHintMessage("LEVEL SELECT");
    }

    public void OnLevelSelectionExit()
    {
        _updateHintMessage("");
    }

    public void OnLevelSelectionPress()
    {
        //AudioManager.Instance.PlayButtonClickSound();  // 添加这行代码
        _updateActive(false);
        levelSelectionMenu?.SendMessage("OnActivate", true);
    }
    public void OnSettingsEnter()
    {
        _updateHintMessage("SETTINGS");
    }

    public void OnSettingsExit()
    {
        _updateHintMessage("");
    }

    public void OnSettingsPress()
    {
        //AudioManager.Instance.PlayButtonClickSound();  // 添加这行代码
        _updateActive(false);
        settingsMenu?.SendMessage("OnActivate", true);
    }

    public void OnQuitEnter()
    {
        _updateHintMessage("QUIT");
    }

    public void OnQuitExit()
    {
        _updateHintMessage("");
    }

    public void OnQuitPress()
    {
        //AudioManager.Instance.PlayButtonClickSound();  // 添加这行代码
        Application.Quit();
    }

    public void OnIconEnter()
    {
        _updateHintMessage("MAIN MENU");
    }

    public void OnIconExit()
    {
        _updateHintMessage("");
    }

    public void OnIconPress()
    {
        // _updateHintMessage("ICON Pressed");
    }

    
}
