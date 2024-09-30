using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class WallNoteView : MonoBehaviour
{
    private Transform alive;
    private TMP_Text text;
    private InputController inputController;
    private void Start()
    {
        alive = transform.Find("Alive");
        text = transform.Find("Alive/Note").GetComponent<TMP_Text>();
        inputController = InputController.GetInstance();
    }

    public void OnShowWallNote(string note)
    {
        alive.gameObject.SetActive(true);
        text.text = note;
        inputController.OnSwitchInputLayer(InputController.InputLayerType.WALLNOTE_LAYER);
    }

    public void OnHideWallNote()
    {
        text.text = "";
        alive.gameObject.SetActive(false);
        inputController.OnSwitchInputLayer(InputController.InputLayerType.PLAY_LAYER);
    }

}
