using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ControllerSettingsTab : MonoBehaviour
{
    public ControllerSettings controllerSettings;
    private InputController inputController;
    void Start()
    {
        inputController = InputController.GetInstance();
    }

    private void OnEnable()
    {
        StartCoroutine(doLateEnable());
    }

    public void OnChangeInputProfile(ToggleGroup toggleGroup)
    {
        string name = toggleGroup.GetFirstActiveToggle().name;
        if (name.Equals("ToggleKM"))
        {
            controllerSettings.inputProfileType = InputController.InputProfileType.KEYBOARD_MOUSE;
            inputController.OnSwitchProfile(InputController.InputProfileType.KEYBOARD_MOUSE);
        } else if(name.Equals("ToggleXBox"))
        {
            controllerSettings.inputProfileType = InputController.InputProfileType.XBOX_CONTROLLER;
            inputController.OnSwitchProfile(InputController.InputProfileType.XBOX_CONTROLLER);
        } else if(name.Equals("TogglePS"))
        {
            controllerSettings.inputProfileType = InputController.InputProfileType.PS_CONTROLLER;
            inputController.OnSwitchProfile(InputController.InputProfileType.PS_CONTROLLER);
        }

    }

    IEnumerator doLateEnable()
    {
        yield return null;
        switch (controllerSettings.inputProfileType)
        {
            case InputController.InputProfileType.KEYBOARD_MOUSE:
                transform.Find("Input/ToggleGroup/ToggleKM").GetComponent<Toggle>().isOn = true;
                break;
            case InputController.InputProfileType.XBOX_CONTROLLER:
                transform.Find("Input/ToggleGroup/ToggleXBox").GetComponent<Toggle>().isOn = true;
                break;
            case InputController.InputProfileType.PS_CONTROLLER:
                transform.Find("Input/ToggleGroup/TogglePS").GetComponent<Toggle>().isOn = true;
                break;
            default:
                break;
        }
    }
}
