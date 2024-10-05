using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using static InputController;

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
        WALLNOTE_LAYER,
        INVENTORY_LAYER,

        TOTAL_COUNT,
    }

    public enum EmulatedAxisButtonState
    {
        PRESSED,
        DOWN,
        UP,

        TOTAL_STATE,
    }

    [Serializable]
    private class EmulatedAxisButtonFrameData
    {
        public bool[] states;   // index = (int)EmulatedAxisButtonState
        public float prevFrameValue;
        public float currFrameValue;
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

    public List<InputLayerType> showCursorLayers;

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

    private Dictionary<InputAction, EmulatedAxisButtonFrameData> emulatedAxisButtonState;

    public InputProfileType currentProfile { get; private set; }
    public InputLayerType currentInputLayer { get; private set; }

    public bool enableInput { get; private set; } = true;

    public UnityEvent enableInputEvent;
    public UnityEvent disableInputEvent;
    public UnityEvent switchInputLayerEvent;
    public UnityEvent switchInputProfileEvent;


    private void Awake()
    {
        // Destroy game object if there is already one exists
        InputController[] controllers = FindObjectsOfType<InputController>();
        if (controllers.Length > 1)
        {
            DestroyImmediate(gameObject);
        }
        else
        {
            // preseve input controller on scene loading
            DontDestroyOnLoad(gameObject);

        }
        
    }

    private void Start()
    {
        currentInputLayer = initLayer;
        currentProfile = initProfile;
    }

    private void OnApplicationFocus(bool focus)
    {
        if (focus)
        {
            toggleCursorVisibility();
        }
    }

    public bool GetKey(InputAction action)
    {
        if (enableInput && InputLayerDict[currentInputLayer].ContainsAction(action))
        {
            if (emulatedAxisButtonState != null && emulatedAxisButtonState.ContainsKey(action))
            {
                return queryEmulatedAxisButtonState(action, EmulatedAxisButtonState.PRESSED);
            }
            return InputProfileDict[currentProfile].GetKey(action);
        }
        return false;
    }

    public bool GetKeyUp(InputAction action)
    {
        if (enableInput && InputLayerDict[currentInputLayer].ContainsAction(action))
        {
            if (emulatedAxisButtonState != null && emulatedAxisButtonState.ContainsKey(action))
            {
                return queryEmulatedAxisButtonState(action, EmulatedAxisButtonState.UP);
            }
            return InputProfileDict[currentProfile].GetKeyUp(action);
        }
        return false;
    }

    public bool GetKeyDown(InputAction action)
    {
        if (InputLayerDict[currentInputLayer].ContainsAction(action))
        {
            if (emulatedAxisButtonState != null && emulatedAxisButtonState.ContainsKey(action))
            {
                return queryEmulatedAxisButtonState(action, EmulatedAxisButtonState.DOWN);
            }
            return InputProfileDict[currentProfile].GetKeyDown(action);
        }
        return false;
    }

    public float GetAxis(InputAxis axis)
    {
        if (enableInput && InputLayerDict[currentInputLayer].ContainsAxis(axis))
        {
            return InputProfileDict[currentProfile].GetAxis(axis);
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

            buildEmulatedAxisButtonStateDict();
            toggleCursorVisibility();
        }
    }

    public void OnSwitchInputLayer(InputLayerType layer)
    {
        if (InputLayerDict.ContainsKey(layer))
        {
            currentInputLayer = layer;
            switchInputLayerEvent.Invoke();

            toggleCursorVisibility();
        }
    }

    private void toggleCursorVisibility()
    {
        // cursor visibility
        if (showCursorLayers.Contains(currentInputLayer))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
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
        } else if(currentProfile == InputProfileType.XBOX_CONTROLLER)
        {
            if (code == KeyCode.None)
            {
                return InputProfileDict[currentProfile].GetButtonAxisName(action);
            } else
            {
                return ControllerAxisButtonData.GetXBoxButtonName(code);
            }
            
        } else if(currentProfile == InputProfileType.PS_CONTROLLER)
        {
            if (code == KeyCode.None)
            {
                return InputProfileDict[currentProfile].GetButtonAxisName(action);
            }
            else
            {
                return ControllerAxisButtonData.GetPSButtonName(code);
            }
        }
        return code.ToString();
    }

    public string GetInputAxisName(InputAxis axis)
    {
        if (currentProfile == InputProfileType.XBOX_CONTROLLER)
        {
            return ControllerAxisButtonData.GetXBoxAxisName(InputProfileDict[currentProfile].GetAxisName(axis));
        }
        return InputProfileDict[currentProfile].GetAxisName(axis);
    }

    public void SetEnableInput(bool enable)
    {
        enableInput = enable;

        if (enable) { enableInputEvent.Invoke(); }
        else { disableInputEvent.Invoke(); }

    }

    private void Update()
    {
        updateEmulatedAxisButton();
    }

    private bool queryEmulatedAxisButtonState(InputAction action, EmulatedAxisButtonState state)
    {
        if (emulatedAxisButtonState != null && emulatedAxisButtonState.ContainsKey(action))
        {
            return emulatedAxisButtonState[action].states[(int)state];
        }
        return false;
    }

    private void buildEmulatedAxisButtonStateDict()
    {
        if (InputProfileDict[currentProfile].actionAxes.Length > 0)
        {
            emulatedAxisButtonState = new Dictionary<InputAction, EmulatedAxisButtonFrameData>();
            for (int i = 0; i < InputProfileDict[currentProfile].actionAxes.Length; i++)
            {
                bool[] states = new bool[(int)EmulatedAxisButtonState.TOTAL_STATE];
                EmulatedAxisButtonFrameData data = new EmulatedAxisButtonFrameData();
                data.states = states;
                data.prevFrameValue = 0;
                data.currFrameValue = 0;
                emulatedAxisButtonState.Add(InputProfileDict[currentProfile].actionAxes[i].action, data);
            }
        }
    }

    private void updateEmulatedAxisButton()
    {
        if (InputProfileDict[currentProfile].actionAxes.Length > 0)
        {
            if (emulatedAxisButtonState == null)
            {
                buildEmulatedAxisButtonStateDict();
            }

            for (int i = 0; i < InputProfileDict[currentProfile].actionAxes.Length; i++)
            {
                InputMapping.ActionAxisMappingElement el = InputProfileDict[currentProfile].actionAxes[i];
                EmulatedAxisButtonFrameData data = emulatedAxisButtonState[el.action];
                data.prevFrameValue = data.currFrameValue;
                data.currFrameValue = InputProfileDict[currentProfile].GetAxis(el.axis);
                for (int j = 0; j < (int)EmulatedAxisButtonState.TOTAL_STATE; j++)
                {
                    switch((EmulatedAxisButtonState)j)
                    {
                        case EmulatedAxisButtonState.PRESSED:
                            if (el.isGreater && data.currFrameValue >= el.threshold)
                            {
                                data.states[j] = true;
                            } else if(!el.isGreater && data.currFrameValue <= el.threshold)
                            {
                                data.states[j] = true;
                            } else
                            {
                                data.states[j] = false;
                            }
                            break;
                        case EmulatedAxisButtonState.UP:
                            if (el.isGreater && data.currFrameValue < el.threshold && data.prevFrameValue >= el.threshold)
                            {
                                data.states[j] = true;
                            }
                            else if (!el.isGreater && data.currFrameValue > el.threshold && data.prevFrameValue <= el.threshold)
                            {
                                data.states[j] = true;
                            }
                            else
                            {
                                data.states[j] = false;
                            }
                            break;
                        case EmulatedAxisButtonState.DOWN:
                            if (el.isGreater && data.currFrameValue >= el.threshold && data.prevFrameValue < el.threshold)
                            {
                                data.states[j] = true;
                            }
                            else if (!el.isGreater && data.currFrameValue <= el.threshold && data.prevFrameValue > el.threshold)
                            {
                                data.states[j] = true;
                            }
                            else
                            {
                                data.states[j] = false;
                            }
                            break;
                        default:
                            break;
                    }
                }
            }
        }
    }


}
