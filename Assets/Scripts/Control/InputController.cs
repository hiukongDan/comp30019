using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class InputController : MonoBehaviour
{
    public enum InputProfileType
    {
        KEYBOARD_MOUSE,
        XBOX_CONTROLLER,
        PS_CONTROLLER,
        NINTENDO_CONTROLLER,

        TOTAL_COUNT,
    }

    public enum InputLayerType
    {
        PLAY_LAYER,
        UI_LAYER,
        WORKBENCH_LAYER,

        TOTAL_COUNT,
    }

    [Serializable]
    public struct InputProfilePair
    {
        public InputProfileType type;
        public InputMapping mapping;
    }

    [Serializable]
    public struct InputLayerPair
    {
        public InputLayerType type;
        public InputLayer layer;
    }

    public InputProfilePair[] inputProfiles;
    public InputLayerPair[] inputLayers;

    public InputProfileType initProfile;
    public InputLayerType initLayer;

    private Dictionary<InputProfileType, InputMapping> inputProfileDict;
    private Dictionary<InputLayerType, InputLayer> inputLayerDict;

    public Dictionary<InputProfileType, InputMapping> InputProfileDict
    {
        get {
            if (inputProfileDict == null)
            {
                inputProfileDict = new Dictionary<InputProfileType, InputMapping>();
                for (int i = 0; i < inputProfiles.Length; i++)
                {
                    inputProfileDict[inputProfiles[i].type] = inputProfiles[i].mapping;
                }
                currentProfile = initProfile;
            }
            return inputProfileDict;
        }
    }

    public Dictionary<InputLayerType, InputLayer> InputLayerDict
    {
        get
        {
            if (inputLayerDict == null)
            {
                inputLayerDict = new Dictionary<InputLayerType, InputLayer>();
                for (int i = 0; i < inputLayers.Length; i++)
                {
                    inputLayerDict[inputLayers[i].type] = (inputLayers[i].layer);
                }
                currentInputLayer = initLayer;
            }
            return inputLayerDict;
        }
    }

    public InputProfileType currentProfile { get; private set; }
    public InputLayerType currentInputLayer { get; private set; }

    public bool enableInput { get; private set; } = true;

    public UnityEvent enableInputEvent;
    public UnityEvent disableInputEvent;
    public UnityEvent switchInputLayerEvent;
    public UnityEvent switchInputProfileEvent;
    

    private void Awake()
    {
        // preseve input controller on scene loading
        DontDestroyOnLoad(gameObject);
    }

    public bool GetKey(InputAction action)
    {
        if (enableInput && InputLayerDict[currentInputLayer].ContainsAction(action))
        {
            return inputProfileDict[currentProfile].GetKey(action);
        }
        return false;
    }

    public bool GetKeyUp(InputAction action)
    {
        if (enableInput && InputLayerDict[currentInputLayer].ContainsAction(action))
        {
            return inputProfileDict[currentProfile].GetKeyUp(action);
        }
        return false;
    }

    public bool GetKeyDown(InputAction action)
    {
        if (InputLayerDict[currentInputLayer].ContainsAction(action))
        {
            return inputProfileDict[currentProfile].GetKeyDown(action);
        }
        return false;
    }

    public float GetAxis(InputAxis axis)
    {
        if (enableInput && InputLayerDict[currentInputLayer].ContainsAxis(axis))
        {
            return inputProfileDict[currentProfile].GetAxis(axis);
        }
        return 0f;
    }

    // Listener callback
    public void OnSwitchProfile(InputProfileType profile)
    {
        if (InputProfileDict.ContainsKey(profile))
        {
            Debug.Log($"Change to profile id={profile}");
            currentProfile = profile;
            switchInputProfileEvent.Invoke();
        }
    }

    public void OnSwitchInputLayer(InputLayerType layer)
    {
        currentInputLayer = layer;
        switchInputLayerEvent.Invoke();
    }

    public static InputController GetInstance()
    {
        GameObject go = GameObject.Find("InputController");
        if (go == null)
        {
            Debug.Log("Please create a game object named: InputController");
            return null;
        }

        InputController controller = go.GetComponent<InputController>();
        if (controller == null)
        {
            Debug.Log("Please assign InputController component to an game object name: InputController");
        }

        return controller;
    }

    public KeyCode GetInputActionKeyCode(InputAction action)
    {
        return InputProfileDict[currentProfile].GetKeyCode(action);
    }

    public string GetInputActionKeyCodeName(InputAction action)
    {
        KeyCode code = GetInputActionKeyCode(action);
        // convert number key code to readable format
        if (code.ToString().StartsWith("Alpha"))
        {
            return code.ToString().Substring(5);
        }
        return code.ToString();
    }

    public string GetInputAxisName(InputAxis axis)
    {
        return InputProfileDict[currentProfile].GetAxisName(axis);
    }

    public void SetEnableInput(bool enable)
    {
        enableInput = enable;

        if (enable) { enableInputEvent.Invoke(); }
        else { disableInputEvent.Invoke(); }

    }

    
}
