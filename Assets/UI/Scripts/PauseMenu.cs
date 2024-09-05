using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : CommandMenu
{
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

    }

    public void OnOptionsEnter()
    {
        _updateHintMessage("OPTIONS");
    }

    public void OnOptionsExit()
    {
        _updateHintMessage("");
    }

    public void OnOptionsPress()
    {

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
    }
}
