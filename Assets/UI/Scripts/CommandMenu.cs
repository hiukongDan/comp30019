using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Parent class for different menu UI
/// <example>
/// Replace button names under prefab CommandMenu/Buttons/ to button names of your choice
/// Create a new script inheriting this class CommandMenu
/// Add hover and press callback for buttons,
/// for example, if a button name is MyButton, then add functions 
/// void OnMyButtonEnter(), void OnMyButtonExit(), void OnMyButtonPress()
/// </example>
/// </summary>
public class CommandMenu : MonoBehaviour
{
    private TMP_Text _hintMessage;
    private bool _active;
    protected InputController inputController;
    protected void OnEnable()
    {
        _hintMessage = transform.Find("Active/Hint")?.GetComponent<TMP_Text>();
        _updateHintMessage("");
        // Debug.Log($"Find Hint?{transform.Find("Active/Hint").GetComponent<TMP_Text>()}");
        _active = transform.Find("Active").gameObject.activeSelf;
        _updateInteractable("All", true);
    }

    protected void Start()
    {
        Transform buttons = transform.Find("Active/Buttons");
        inputController = InputController.GetInstance();
        if (buttons != null)
        {
            int childCount = buttons.childCount;
            for (int i = 0; i < childCount; i++)
            {
                Button b = buttons.GetChild(i).GetComponent<Button>();
                EventTrigger et = buttons.GetChild(i).GetComponent<EventTrigger>();
                if (b != null && et != null)
                {
                    string name = b.name;
                    EventTrigger.Entry entryEnter = new EventTrigger.Entry();
                    entryEnter.eventID = EventTriggerType.PointerEnter;
                    entryEnter.callback.AddListener((data) => { SendMessage($"On{name}Enter"); });
                    et.triggers.Add(entryEnter);

                    EventTrigger.Entry entryExit = new EventTrigger.Entry();
                    entryExit.eventID = EventTriggerType.PointerExit;
                    entryExit.callback.AddListener((data) => { SendMessage($"On{name}Exit"); });
                    et.triggers.Add(entryExit);

                    EventTrigger.Entry entryPress = new EventTrigger.Entry();
                    entryPress.eventID = EventTriggerType.PointerClick;
                    entryPress.callback.AddListener((data) => { SendMessage($"On{name}Press"); });
                    et.triggers.Add(entryPress);
                }
            }
        }
    }

    protected void _updateHintMessage(string msg)
    {
        if (_hintMessage != null)
        {
            _hintMessage.text = msg;
            // Debug.Log($"hint message: {msg}");
        }
    }

    protected void _updateActive(bool active)
    {
        _active = active;
        transform.Find("Active").gameObject.SetActive(active);
    }

    /// <summary>
    /// Set button interactable
    /// </summary>
    /// <param name="buttonName">Button name to set interactable, or "All" to set all buttons</param>
    /// <param name="interactable"></param>
    protected void _updateInteractable(string buttonName, bool interactable)
    {
        if (buttonName == "All")
        {
            Transform buttons = transform.Find("Active/Buttons");
            if (buttons != null)
            {
                int childCount = buttons.childCount;
                for (int i = 0; i < childCount; i++)
                {
                    Button b = buttons.GetChild(i).GetComponent<Button>();
                    b.interactable = interactable;
                }
            }
        } else
        {
            Transform buttonTrans = transform.Find($"Active/Buttons/{buttonName}");
            if (buttonTrans != null)
            {
                buttonTrans.GetComponent<Button>().interactable = interactable;
            }
        }
    }

    protected void OnUIReturn()
    {

    }

    public void OnActivate(bool active)
    {
        _updateActive(active);
    }
}
