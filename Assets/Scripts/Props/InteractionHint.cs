using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GameHUD;

public class InteractionHint : MonoBehaviour
{
    public InputAction action;
    public string actionName;
    public string playerTag;
    public Transform hintPosition;

    private InputController inputController;
    private GameHUD gameHUD;

    private GameHUD.UpdateHintEventData updateHintEventData;

    void Start()
    {
        inputController = InputController.GetInstance();
        gameHUD = GameObject.Find("/Canvas/GameHUD").GetComponent<GameHUD>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == playerTag)
        {
            updateHintMessage();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == playerTag)
        {
            clearHintMessage();
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.tag == playerTag)
        {
            if (inputController.currentInputLayer == InputController.InputLayerType.PLAY_LAYER)
            {
                updateHintMessage();
            } else
            {
                clearHintMessage();
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    protected void updateHintMessage()
    {
        updateHintEventData.hint = $"{inputController.GetInputActionKeyCodeName(action)}: {actionName}";
        updateHintEventData.screenLocation = Camera.main.WorldToScreenPoint(hintPosition.position);
        gameHUD?.SendMessage("OnUpdateHint", updateHintEventData);
    }

    protected void clearHintMessage()
    {
        updateHintEventData.hint = "";
        gameHUD?.SendMessage("OnUpdateHint", updateHintEventData);
    }
}
