using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundMusicManager : MonoBehaviour
{
    private InputController inputController;

    // Start is called before the first frame update
    void Start()
    {
        inputController = InputController.GetInstance();    
    }

    // Update is called once per frame
    void Update()
    {
        // check kep TAB input
        if (inputController.GetKeyDown(InputAction.PAUSE))
        {
            if (inputController.currentInputLayer == InputController.InputLayerType.PLAY_LAYER)
            {
                // stop background music when in UI layer
                inputController.OnSwitchInputLayer(InputController.InputLayerType.UI_LAYER);
                PauseMusic();
            }
            else if (inputController.currentInputLayer == InputController.InputLayerType.UI_LAYER)
            {
                // resume music when back to play layer
                inputController.OnSwitchInputLayer(InputController.InputLayerType.PLAY_LAYER);
                ResumeMusic();
            }
        }
    }

    // stop background music
    void PauseMusic()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.musicSource.Pause();
        }
    }

    // resume background music
    void ResumeMusic()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.musicSource.UnPause();
        }
    }
}
