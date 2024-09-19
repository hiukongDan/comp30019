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

    private InputProfileType currentProfile;
    private InputLayerType currentInputLayer;

    private void Awake()
    {
        if (inputProfileDict == null)
        {
            inputProfileDict = new Dictionary<InputProfileType, InputMapping>();
            for (int i = 0; i < inputProfiles.Length; i++)
            {
                inputProfileDict[inputProfiles[i].type] = inputProfiles[i].mapping;
            }
            currentProfile = initProfile;
        }

        if (inputLayerDict == null)
        {
            inputLayerDict = new Dictionary<InputLayerType, InputLayer>();
            for (int i = 0; i < inputLayers.Length; i++)
            {
                inputLayerDict[inputLayers[i].type] = (inputLayers[i].layer);
            }
            currentInputLayer = initLayer;
        }

        // preseve input controller on scene loading
        DontDestroyOnLoad(gameObject);
    }

    public bool GetKey(InputAction action)
    {
        if (inputLayerDict[currentInputLayer].ContainsAction(action))
        {
            return inputProfileDict[currentProfile].GetKey(action);
        }
        return false;
    }

    public bool GetKeyUp(InputAction action)
    {
        if (inputLayerDict[currentInputLayer].ContainsAction(action))
        {
            return inputProfileDict[currentProfile].GetKeyUp(action);
        }
        return false;
    }

    public bool GetKeyDown(InputAction action)
    {
        if (inputLayerDict[currentInputLayer].ContainsAction(action))
        {
            return inputProfileDict[currentProfile].GetKeyDown(action);
        }
        return false;
    }

    public float GetAxis(InputAxis axis)
    {
        if (inputLayerDict[currentInputLayer].ContainsAxis(axis))
        {
            return inputProfileDict[currentProfile].GetAxis(axis);
        }
        return 0f;
    }

    // Listener callback
    public void OnSwitchProfile(InputProfileType profile)
    {
        if (inputProfileDict.ContainsKey(profile))
        {
            Debug.Log($"Change to profile id={profile}");
            currentProfile = profile;
        }
    }

    public void OnSwitchInputLayer(InputLayerType layer)
    {
        currentInputLayer = layer;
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

    
}
