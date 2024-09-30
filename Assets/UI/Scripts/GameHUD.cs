using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UIElements;

public class GameHUD : MonoBehaviour
{
    private TMP_Text m_hint;
    private TMP_Text m_keyHint;

    private InputController inputController;

    public struct UpdateHintEventData
    {
        public string hint;
        public Vector3 screenLocation;
    }

    void Start()
    {
        m_hint = transform.Find("Alive/Hint").GetComponent<TMP_Text>();
        m_keyHint = transform.Find("Alive/KeyHint").GetComponent<TMP_Text>();

        inputController = InputController.GetInstance();
        inputController.enableInputEvent.AddListener(OnEnableInput);
        inputController.disableInputEvent.AddListener(OnDisableInput);
        inputController.switchInputLayerEvent.AddListener(OnSwitchInputLayer);
        inputController.switchInputProfileEvent.AddListener(OnSwitchInputProfile);

        OnSwitchInputLayer();
    }

    void OnUpdateHint(UpdateHintEventData eventData)
    {
        m_hint.text = eventData.hint;
        m_hint.rectTransform.position = eventData.screenLocation;
    }

    void OnUpdateKeyHint(string keyHint)
    {
        m_keyHint.text = keyHint;
    }

    void OnEnableInput()
    {
        m_hint.gameObject.SetActive(true);
        m_keyHint.gameObject.SetActive(true);
    }


    void OnDisableInput()
    {
        m_hint.gameObject.SetActive(false);
        m_keyHint.gameObject.SetActive(false);
    }

    void OnSwitchInputLayer()
    {
        if (inputController.currentInputLayer == InputController.InputLayerType.PLAY_LAYER)
        {
            string switchSpore = $"Switch Spore: {inputController.GetInputActionKeyCodeName(InputAction.CHANGE_SPORE_LEFT)}, {inputController.GetInputActionKeyCodeName(InputAction.CHANGE_SPORE_RIGHT)}";
            string switchPotion = $"Switch Potion: {inputController.GetInputActionKeyCodeName(InputAction.CHANGE_POTION_LEFT)}, {inputController.GetInputActionKeyCodeName(InputAction.CHANGE_POTION_RIGHT)}";
            m_keyHint.text = switchSpore + "     " + switchPotion;
        }
        else if (inputController.currentInputLayer == InputController.InputLayerType.UI_LAYER)
        {
            string strReturn = $"Return: {inputController.GetInputActionKeyCodeName(InputAction.UI_RETURN)}";
            string strConfirm = $"Confirm: {inputController.GetInputActionKeyCodeName(InputAction.UI_CONFIRM)}";

            m_keyHint.text = strReturn + "     " + strConfirm;
        } else if (inputController.currentInputLayer == InputController.InputLayerType.WORKBENCH_LAYER)
        {
            string strReturn = $"Return: {inputController.GetInputActionKeyCodeName(InputAction.UI_RETURN)}";
            string strBrew = $"Brew: Hold {inputController.GetInputActionKeyCodeName(InputAction.UI_CONFIRM)}";

            m_keyHint.text = strReturn + "     " + strBrew;
        } else if(inputController.currentInputLayer == InputController.InputLayerType.WALLNOTE_LAYER)
        {
            string strReturn = $"Return: {inputController.GetInputActionKeyCodeName(InputAction.UI_RETURN)}";

            m_keyHint.text = strReturn;
        }
    }

    void OnSwitchInputProfile()
    {
        OnSwitchInputLayer();
    }

    
    
}
