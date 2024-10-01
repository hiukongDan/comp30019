using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class InteractionHint : MonoBehaviour
{
    public InputAction interactAction;
    public InputAction returnAction;
    public string actionName;
    public string playerTag;
    public Transform hintPosition;
    public UnityEvent interactionEvent;
    public UnityEvent returnEvent;

    private bool isInteracted;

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
            StartCoroutine(doListenToPlayerKey());
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == playerTag)
        {
            clearHintMessage();
            StopAllCoroutines();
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

    IEnumerator doListenToPlayerKey()
    {
        isInteracted = false;
        while(true)
        {
            if (inputController.currentInputLayer == InputController.InputLayerType.PLAY_LAYER
            && !isInteracted
            && inputController.GetKeyDown(interactAction))
            {
                interactionEvent.Invoke();
                isInteracted = true;
            } else if(inputController.currentInputLayer != InputController.InputLayerType.PLAY_LAYER
            && isInteracted
            && inputController.GetKeyDown(returnAction))
            {
                isInteracted = false;
                returnEvent.Invoke();
            }
            yield return null;
        }
    }

    protected void updateHintMessage()
    {
        updateHintEventData.hint = $"{actionName}: {gameHUD.keyColorTag}{inputController.GetInputActionKeyCodeName(interactAction)}{gameHUD.keyColorTagClose}";
        updateHintEventData.screenLocation = Camera.main.WorldToScreenPoint(hintPosition.position);
        gameHUD?.SendMessage("OnUpdateHint", updateHintEventData);
    }

    protected void clearHintMessage()
    {
        updateHintEventData.hint = "";
        gameHUD?.SendMessage("OnUpdateHint", updateHintEventData);
    }
}
