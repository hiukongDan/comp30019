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
    public string levelSelection;
    public SettingsMenu settingsMenu;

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
        _updateInteractable("Resume", false);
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
        SceneManager.LoadSceneAsync(levelSelection);
        _updateInteractable("All", false);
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
