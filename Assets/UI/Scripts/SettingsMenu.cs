using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SettingsMenu : CommandMenu
{
    // Resume/Back, Camera, Graphics, Controller, Sound
    public CommandMenu prevMenu;

    public readonly List<string> tabList = new List<string>{"Camera", "Graphics", "Controller", "Sound"};

    public void OnBackEnter()
    {
        _updateHintMessage("GO BACK");
    }

    public void OnBackExit()
    {
        _updateHintMessage("");
    }

    public void OnBackPress()
    {
        _updateActive(false);
        prevMenu?.SendMessage("OnActivate", true);
    }

    public void OnCameraEnter()
    {
        _updateHintMessage("CAMERA SETTINGS");
    }

    public void OnCameraExit()
    {
        _updateHintMessage("");
    }

    public void OnCameraPress()
    {
        openTab("Camera");
    }

    public void OnGraphicsEnter()
    {
        _updateHintMessage("GRAPHICS SETTINGS");
    }

    public void OnGraphicsExit()
    {
        _updateHintMessage("");
    }

    public void OnGraphicsPress()
    {
        openTab("Graphics");
    }

    public void OnControllerEnter()
    {
        _updateHintMessage("CONTROLLER SETTINGS");
    }

    public void OnControllerExit()
    {
        _updateHintMessage("");
    }

    public void OnControllerPress()
    {
        openTab("Controller");
    }

    public void OnSoundEnter()
    {
        _updateHintMessage("SOUND SETTINGS");
    }

    public void OnSoundExit()
    {
        _updateHintMessage("");
    }

    public void OnSoundPress()
    {
        openTab("Sound");
    }

    public void OnIconEnter()
    {
        _updateHintMessage("SETTINGS");
    }

    public void OnIconExit()
    {
        _updateHintMessage("");
    }

    public void OnIconPress()
    {

    }

    protected new void OnUIReturn()
    {
        OnBackPress();
    }

    private void openTab(string tab)
    {
        if (tabList.Contains(tab))
        {
            closeAllTabs();
            transform.Find($"Active/Panels/{tab}").gameObject.SetActive(true);
            transform.Find($"Active/Panels/Title").GetComponent<TMP_Text>().text = tab;
        }
    }

    private void closeAllTabs()
    {
        Transform panel = transform.Find("Active/Panels");
        foreach (string t in tabList)
        {
            panel.Find(t).gameObject.SetActive(false);
        }
    }
}
