using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelectionMenu : CommandMenu
{
    // Start, Left, Right, Info, Return to menu
    public MainMenu mainMenu;
    void OnStartEnter()
    {
        _updateHintMessage("START");
    }

    void OnStartExit()
    {
        _updateHintMessage("");
    }

    void OnStartPress()
    {

    }

    void OnLeftEnter()
    {
        _updateHintMessage("SELECT LEFT");
    }

    void OnLeftExit()
    {
        _updateHintMessage("");
    }

    void OnLeftPress()
    {

    }

    void OnRightEnter()
    {
        _updateHintMessage("SELECT RIGHT");
    }

    void OnRightExit()
    {
        _updateHintMessage("");
    }

    void OnRightPress()
    {

    }

    void OnInfoEnter()
    {
        _updateHintMessage("INFORMATION");
    }

    void OnInfoExit()
    {
        _updateHintMessage("");
    }

    void OnInfoPress()
    {

    }

    void OnReturnToMenuEnter()
    {
        _updateHintMessage("RETURN TO MAIN MENU");
    }

    void OnReturnToMenuExit()
    {
        _updateHintMessage("");
    }

    void OnReturnToMenuPress()
    {
        _updateActive(false);
        mainMenu?.SendMessage("OnActivate", true);
    }

    void OnIconEnter()
    {
        _updateHintMessage("LEVEL SELECTION");
    }

    void OnIconExit()
    {
        _updateHintMessage("");
    }

    void OnIconPress()
    {

    }
}
