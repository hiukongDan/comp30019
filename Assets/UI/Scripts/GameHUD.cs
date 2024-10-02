using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UIElements;
using Unity.VisualScripting;

public class GameHUD : MonoBehaviour
{
    public Color keyColor = new Color(0.2336241f, 0.4716981f, 0.3851258f);
    private TMP_Text m_hint;
    private TMP_Text m_keyHint;
    private Transform m_HP;
    private Transform m_item;

    private InputController inputController;
    public string keyColorTag { get; private set; }
    public readonly string keyColorTagClose = "</color>";

    public struct UpdateHintEventData
    {
        public string hint;
        public Vector3 screenLocation;
    }

    void Start()
    {
        m_hint = transform.Find("Active/Hint").GetComponent<TMP_Text>();
        m_keyHint = transform.Find("Active/KeyHint").GetComponent<TMP_Text>();
        m_HP = transform.Find("Active/HP");
        m_item = transform.Find("Active/Item");
        //m_potion = transform.Find("Active/Item/Potion");
        //m_spore = transform.Find("Active/Item/Spore");

        keyColorTag = $"<color=#{keyColor.ToHexString()}>";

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
            string switchSpore  = $"Switch Spore: {keyColorTag}{inputController.GetInputActionKeyCodeName(InputAction.CHANGE_SPORE_LEFT)}, {inputController.GetInputActionKeyCodeName(InputAction.CHANGE_SPORE_RIGHT)}{keyColorTagClose}";
            string switchPotion = $"Switch Potion: {keyColorTag}{inputController.GetInputActionKeyCodeName(InputAction.CHANGE_POTION_LEFT)}, {inputController.GetInputActionKeyCodeName(InputAction.CHANGE_POTION_RIGHT)}{keyColorTagClose}";
            string shoot        = $"Shoot Spore: {keyColorTag}{inputController.GetInputActionKeyCodeName(InputAction.FIRE)}{keyColorTagClose}";
            string usePotion    = $"Use Potion: {keyColorTag}{inputController.GetInputActionKeyCodeName(InputAction.USE_ITEM)}{keyColorTagClose}";
            string zoom         = $"Observe: <i>Hold</i> {keyColorTag}{inputController.GetInputActionKeyCodeName(InputAction.ZOOM)}{keyColorTagClose}";
            string sprint       = $"Sprint: <i>Hold</i> {keyColorTag}{inputController.GetInputActionKeyCodeName(InputAction.SPEED_UP)}{keyColorTagClose}";
            string inventory    = $"Open Inventory: {keyColorTag}{inputController.GetInputActionKeyCodeName(InputAction.OPEN_INVENTORY)}{keyColorTagClose}";
            m_keyHint.text = shoot + " " + sprint + " " + zoom + "<br>" + usePotion + " " + switchSpore + " " + switchPotion + "<br>" + inventory;

            setStatusDisplayActive(true);
        }
        else if (inputController.currentInputLayer == InputController.InputLayerType.UI_LAYER)
        {
            string strReturn = $"Return: {keyColorTag}{inputController.GetInputActionKeyCodeName(InputAction.UI_RETURN)}{keyColorTagClose}";
            string strConfirm = $"Confirm: {keyColorTag}{inputController.GetInputActionKeyCodeName(InputAction.UI_CONFIRM)}{keyColorTagClose}";

            m_keyHint.text = strReturn + " " + strConfirm;

            setStatusDisplayActive(false);
        } else if (inputController.currentInputLayer == InputController.InputLayerType.WORKBENCH_LAYER)
        {
            string strReturn = $"Return: {keyColorTag}{inputController.GetInputActionKeyCodeName(InputAction.UI_RETURN)}{keyColorTagClose}";
            string strMake = $"Make Potion: <i>Hold</i> {keyColorTag}{inputController.GetInputActionKeyCodeName(InputAction.UI_CONFIRM)}{keyColorTagClose}";

            m_keyHint.text = strReturn + " " + strMake;

            setStatusDisplayActive(false);
        } else if(inputController.currentInputLayer == InputController.InputLayerType.WALLNOTE_LAYER)
        {
            string strReturn = $"Return: {keyColorTag}{inputController.GetInputActionKeyCodeName(InputAction.UI_RETURN)}{keyColorTagClose}";

            m_keyHint.text = strReturn;

            setStatusDisplayActive(false);
        } else if(inputController.currentInputLayer == InputController.InputLayerType.INVENTORY_LAYER)
        {
            string strReturn = $"Return: {keyColorTag}{inputController.GetInputActionKeyCodeName(InputAction.UI_RETURN)}{keyColorTagClose}";

            m_keyHint.text = strReturn;

            setStatusDisplayActive(false);
        }
    }

    void OnSwitchInputProfile()
    {
        OnSwitchInputLayer();
    }

    void setStatusDisplayActive(bool active)
    {
        m_HP.gameObject.SetActive(active);
        m_item.gameObject.SetActive(active);
    }

    
    
}
