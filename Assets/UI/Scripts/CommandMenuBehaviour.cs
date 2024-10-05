using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CommandMenuBehaviour : MonoBehaviour
{
    public InputController.InputLayerType layerType;
    public int initButtonIndex;

    private List<Transform> btnList;

    private InputController inputController;

    private int currentSelect = 0;

    protected void Start()
    {
        inputController = InputController.GetInstance();
        Transform buttons = transform.Find("Buttons");
        btnList = new List<Transform>();
        if (buttons != null)
        {
            for (int i = 0; i < buttons.childCount; i++)
            {
                Button button = buttons.GetChild(i).GetComponent<Button>();
                btnList.Add(button.transform);
                int _i = i;
                button.onClick.AddListener(() => { OnSelectButton(_i); });
            }
        }
        StartCoroutine(doLateStart());
    }

    protected void OnEnable()
    {
        // default select
        OnSelectButton(initButtonIndex);
    }

    void Update()
    {
        if (inputController.currentInputLayer == layerType)
        {
            ProcessInput();
        }
    }

    protected void ProcessInput()
    {
        if (inputController.GetKeyDown(InputAction.UI_SELECT_LEFT))
        {
            OnSelectButton((currentSelect - 1 + (btnList != null ? btnList.Count : 0)) % btnList.Count);
        }
        else if (inputController.GetKeyDown(InputAction.UI_SELECT_RIGHT))
        {
            OnSelectButton((currentSelect + 1) % btnList.Count);
        }
        else if (inputController.GetKeyDown(InputAction.UI_CONFIRM))
        {
            OnClickButton(currentSelect);
        }
        else if (inputController.GetKeyDown(InputAction.UI_RETURN))
        {
            SendMessageUpwards("OnUIReturn");
        }
    }

    protected void OnSelectButton(int index)
    {
        if (btnList != null && btnList.Count > 0)
        {
            // deselect current selected button
            btnList[currentSelect].GetComponent<Button>().OnPointerExit(null);
            btnList[currentSelect].GetComponent<EventTrigger>().OnPointerExit(null);
            // select button
            currentSelect = index;
            btnList[currentSelect].GetComponent<Button>().OnPointerEnter(null);
            btnList[currentSelect].GetComponent<EventTrigger>().OnPointerEnter(null);
        }
    }

    protected void OnClickButton(int index)
    {
        if (btnList != null && btnList.Count > 0)
        {
            // deselect current selected button
            btnList[currentSelect].GetComponent<Button>().OnPointerExit(null);
            btnList[currentSelect].GetComponent<EventTrigger>().OnPointerExit(null);
            // select button
            currentSelect = index;
            PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
            pointerEventData.button = PointerEventData.InputButton.Left;
            btnList[currentSelect].GetComponent<Button>().OnPointerClick(pointerEventData);
            btnList[currentSelect].GetComponent<EventTrigger>().OnPointerClick(pointerEventData);
        }
    }

    protected IEnumerator doLateStart()
    {
        yield return new WaitForEndOfFrame();
        OnSelectButton(initButtonIndex);
    }
}
