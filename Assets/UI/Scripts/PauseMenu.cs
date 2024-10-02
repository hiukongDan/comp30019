using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : CommandMenu
{
    public SettingsMenu settingsMenu;
    private void OnDisable()
    {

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
        _updateActive(false);
        inputController.OnSwitchInputLayer(InputController.InputLayerType.PLAY_LAYER);

        if (inputController.currentProfile == InputController.InputProfileType.KEYBOARD_MOUSE)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void OnRestartEnter()
    {
        _updateHintMessage("RESTART");
    }

    public void OnRestartExit()
    {
        _updateHintMessage("");
    }

    public void OnRestartPress()
    {
        //_updateHintMessage("NEW Pressed");
        _updateHintMessage("Loading...");

        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().name);
        _updateInteractable("All", false);
        inputController.OnSwitchInputLayer(InputController.InputLayerType.PLAY_LAYER);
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

    public void OnMainMenuEnter()
    {
        _updateHintMessage("MAIN MENU");
    }

    public void OnMainMenuExit()
    {
        _updateHintMessage("");
    }

    public void OnMainMenuPress()
    {
        SceneManager.LoadScene("MainMenu");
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

    }

    public void OnIconEnter()
    {
        _updateHintMessage("PAUSE MENU");
    }

    public void OnIconExit()
    {
        _updateHintMessage("");
    }

    public void OnIconPress()
    {

    }

    /** UI Controller messages */
    public void OnPauseGame()
    {
        _updateActive(true);
        inputController.OnSwitchInputLayer(InputController.InputLayerType.UI_LAYER);
        if (inputController.currentProfile == InputController.InputProfileType.KEYBOARD_MOUSE)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
