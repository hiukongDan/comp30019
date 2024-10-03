using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SettingsMenu : CommandMenu
{
    // Resume/Back, Camera, Graphics, Controller, Sound
    public CommandMenu prevMenu;

    public CameraSettings cameraSettings;
    public GraphicsSettings graphicsSettings;
    public SoundSettings soundSettings;
    public ControllerSettings controllerSettings;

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
}
