using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIController : MonoBehaviour
{
    public PauseMenu pauseMenu;

    private InputController inputController;

    private void Start()
    {
        inputController = InputController.GetInstance();
    }

    // Update is called once per frame
    void Update()
    {
        if (inputController.currentInputLayer == InputController.InputLayerType.PLAY_LAYER 
            && inputController.GetKeyDown(InputAction.PAUSE))
        {
            pauseMenu?.SendMessage("OnPauseGame");
        }
    }
}
